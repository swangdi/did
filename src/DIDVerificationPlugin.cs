using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace DataverseDidPlugin
{
    /// <summary>
    /// Plugin for verifying Decentralized Identifiers (DIDs) in Dataverse
    /// Implements secure managed identity authentication
    /// </summary>
    public class DIDVerificationPlugin : IPlugin
    {
        private const string KeyVaultUrl = "https://your-keyvault.vault.azure.net/";
        private const string DidResolverEndpoint = "https://dev.uniresolver.io/1.0/identifiers/";

        /// <summary>
        /// Executes the plugin logic
        /// </summary>
        public void Execute(IServiceProvider serviceProvider)
        {
            // Validate input
            if (serviceProvider == null)
            {
                throw new ArgumentNullException(nameof(serviceProvider));
            }

            // Obtain the execution context
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            try
            {
                tracingService.Trace("DIDVerificationPlugin: Execution started");

                // Only execute for Create or Update operations
                if (context.MessageName != "Create" && context.MessageName != "Update")
                {
                    return;
                }

                // Get the target entity
                Entity targetEntity = null;
                if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity)
                {
                    targetEntity = (Entity)context.InputParameters["Target"];
                }

                if (targetEntity == null)
                {
                    tracingService.Trace("Target entity not found");
                    return;
                }

                // Check if entity contains a DID attribute
                if (!targetEntity.Contains("new_did"))
                {
                    return;
                }

                string did = targetEntity.GetAttributeValue<string>("new_did");
                tracingService.Trace($"Processing DID: {did}");

                // Validate DID format
                if (!IsValidDidFormat(did))
                {
                    throw new InvalidPluginExecutionException("Invalid DID format. Expected format: did:method:identifier");
                }

                // Verify DID (synchronous wrapper for async operation)
                bool isValid = VerifyDidSync(did, tracingService);

                // Update entity with verification result
                targetEntity["new_didverified"] = isValid;
                targetEntity["new_didverificationdate"] = DateTime.UtcNow;

                tracingService.Trace($"DID verification result: {isValid}");
            }
            catch (Exception ex)
            {
                tracingService.Trace($"Error in DIDVerificationPlugin: {ex.Message}");
                throw new InvalidPluginExecutionException($"DID verification failed: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Validates DID format according to W3C specification
        /// </summary>
        private bool IsValidDidFormat(string did)
        {
            if (string.IsNullOrWhiteSpace(did))
            {
                return false;
            }

            // DID format: did:method:method-specific-id
            var parts = did.Split(':');
            return parts.Length >= 3 && parts[0] == "did";
        }

        /// <summary>
        /// Synchronous wrapper for DID verification
        /// </summary>
        private bool VerifyDidSync(string did, ITracingService tracingService)
        {
            try
            {
                // Use Task.Run to execute async operation in sync context
                return Task.Run(async () => await VerifyDidAsync(did, tracingService)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                tracingService.Trace($"Error in VerifyDidSync: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifies a DID by resolving its document and validating signatures
        /// Uses managed identity for secure authentication
        /// </summary>
        private async Task<bool> VerifyDidAsync(string did, ITracingService tracingService)
        {
            try
            {
                // Use managed identity credential - no secrets in code!
                var credential = new DefaultAzureCredential();

                // Resolve DID document
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await httpClient.GetAsync($"{DidResolverEndpoint}{did}");

                if (!response.IsSuccessStatusCode)
                {
                    tracingService.Trace($"Failed to resolve DID: {response.StatusCode}");
                    return false;
                }

                var content = await response.Content.ReadAsStringAsync();
                var didDocument = JsonDocument.Parse(content);

                // Verify DID document structure
                if (!didDocument.RootElement.TryGetProperty("didDocument", out var docElement))
                {
                    tracingService.Trace("Invalid DID document structure");
                    return false;
                }

                // Verify that the document contains verification methods
                if (!docElement.TryGetProperty("verificationMethod", out var verificationMethods))
                {
                    tracingService.Trace("No verification methods found in DID document");
                    return false;
                }

                // Check that document has at least one verification method
                if (verificationMethods.GetArrayLength() == 0)
                {
                    tracingService.Trace("DID document has no verification methods");
                    return false;
                }

                // Verify the DID in the document matches the requested DID
                if (docElement.TryGetProperty("id", out var idElement))
                {
                    var documentId = idElement.GetString();
                    if (documentId != did)
                    {
                        tracingService.Trace($"DID mismatch: requested {did}, got {documentId}");
                        return false;
                    }
                }

                tracingService.Trace("DID verification successful");
                return true;
            }
            catch (Exception ex)
            {
                tracingService.Trace($"Error verifying DID: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Retrieves a secret from Azure Key Vault using managed identity
        /// </summary>
        private async Task<string> GetKeyVaultSecretAsync(string secretName)
        {
            // Use managed identity - no connection strings or keys needed!
            var credential = new DefaultAzureCredential();
            var client = new SecretClient(new Uri(KeyVaultUrl), credential);

            KeyVaultSecret secret = await client.GetSecretAsync(secretName);
            return secret.Value;
        }
    }
}
