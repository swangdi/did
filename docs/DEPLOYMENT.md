# Deployment Guide for Dataverse DID Plugin

## Prerequisites

Before deploying the DID plugin, ensure you have:

- [ ] Microsoft Dataverse environment (with admin access)
- [ ] Azure subscription with appropriate permissions
- [ ] Visual Studio 2022 or later with .NET development workload
- [ ] Plugin Registration Tool or Power Platform CLI
- [ ] Azure CLI installed (for managed identity setup)

## Step 1: Build the Plugin

### 1.1 Clone the Repository

```bash
git clone https://github.com/swangdi/did.git
cd did/src
```

### 1.2 Restore NuGet Packages

```bash
dotnet restore DataverseDidPlugin.csproj
```

### 1.3 Build the Project

```bash
dotnet build DataverseDidPlugin.csproj --configuration Release
```

The compiled assembly will be located at:
```
bin/Release/net462/DataverseDidPlugin.dll
```

## Step 2: Set Up Azure Managed Identity

### 2.1 Create a Managed Identity

Using Azure Portal:
1. Navigate to Azure Portal > Managed Identities
2. Click "Create"
3. Fill in details:
   - Subscription: Your subscription
   - Resource group: Your resource group
   - Region: Same as Dataverse
   - Name: `dataverse-did-plugin-mi`
4. Click "Review + Create"

Using Azure CLI:
```bash
az identity create \
  --name dataverse-did-plugin-mi \
  --resource-group your-resource-group \
  --location eastus
```

### 2.2 Configure Federated Credentials

1. Get your Dataverse environment ID:
```powershell
# Using Power Platform CLI
pac env list
```

2. Configure federated credential in Azure Portal:
   - Navigate to your managed identity
   - Click "Federated credentials" > "Add Credential"
   - Scenario: "Other issuer"
   - Issuer: `https://login.microsoftonline.com/{tenant-id}/v2.0`
   - Subject identifier: Format depends on your setup
   - Audience: `api://dataverse`

### 2.3 Grant Key Vault Access

```bash
az keyvault set-policy \
  --name your-keyvault \
  --object-id {managed-identity-object-id} \
  --secret-permissions get list
```

## Step 3: Configure Dataverse Environment

### 3.1 Create Custom Fields

Create these fields on your target entity (e.g., Contact):

| Field Name | Type | Description |
|------------|------|-------------|
| `new_did` | Text | Stores the DID identifier |
| `new_didverified` | Boolean | Verification status |
| `new_didverificationdate` | DateTime | Last verification timestamp |

Using Power Apps:
1. Navigate to Power Apps (make.powerapps.com)
2. Select your environment
3. Go to Tables > Contact (or your target entity)
4. Add the custom fields

### 3.2 Configure Security Roles

Ensure the plugin has appropriate permissions:
1. Navigate to Settings > Security > Security Roles
2. Create or modify a role for the plugin
3. Grant Read/Write access to entities with DID fields

## Step 4: Register the Plugin

### Option A: Using Plugin Registration Tool

1. **Download and Launch PRT**
   - Download from [Microsoft](https://www.nuget.org/packages/Microsoft.CrmSdk.XrmTooling.PluginRegistrationTool)
   - Extract and run `PluginRegistration.exe`

2. **Connect to Environment**
   - Click "Create new Connection"
   - Select "Office 365" deployment type
   - Enter your credentials
   - Select your environment

3. **Register Assembly**
   - Click "Register" > "Register New Assembly"
   - Select `DataverseDidPlugin.dll`
   - Choose isolation mode: "Sandbox"
   - Click "Register Selected Plugins"

4. **Register Plugin Step**
   - Right-click the plugin > "Register New Step"
   - Message: `Create` or `Update`
   - Primary Entity: `contact` (or your target entity)
   - Event Pipeline Stage: `PreOperation` (recommended)
   - Execution Mode: `Synchronous`
   - Click "Register New Step"

### Option B: Using Power Platform CLI

```bash
# Authenticate
pac auth create --url https://your-org.crm.dynamics.com

# Register plugin
pac plugin push \
  --assembly DataverseDidPlugin.dll \
  --verbose
```

## Step 5: Associate Managed Identity

### 5.1 Link Managed Identity to Plugin

Using Power Platform Admin Center:
1. Navigate to admin.powerplatform.microsoft.com
2. Select your environment
3. Go to Settings > Product > Features
4. Enable "Managed Identities for plugins"
5. Associate your managed identity with the plugin assembly

Using PowerShell:
```powershell
# Install Power Platform PowerShell module
Install-Module -Name Microsoft.PowerApps.Administration.PowerShell

# Connect
Add-PowerAppsAccount

# Link managed identity
Set-PowerPlatformPluginManagedIdentity `
  -EnvironmentName your-environment `
  -PluginAssemblyId {plugin-assembly-id} `
  -ManagedIdentityId {managed-identity-id}
```

## Step 6: Configure Application Settings

### 6.1 Update Configuration in Plugin

Update constants in `DIDVerificationPlugin.cs` if needed:

```csharp
private const string KeyVaultUrl = "https://your-keyvault.vault.azure.net/";
private const string DidResolverEndpoint = "https://dev.uniresolver.io/1.0/identifiers/";
```

### 6.2 Store Secrets in Key Vault

```bash
# Create Key Vault if needed
az keyvault create \
  --name your-keyvault \
  --resource-group your-resource-group \
  --location eastus

# Add secrets
az keyvault secret set \
  --vault-name your-keyvault \
  --name "DidResolverApiKey" \
  --value "your-api-key"
```

## Step 7: Test the Deployment

### 7.1 Basic Functionality Test

1. Create a test record in Dataverse
2. Set the `new_did` field to a valid DID (e.g., `did:web:example.com`)
3. Save the record
4. Verify that:
   - Plugin executes without errors
   - `new_didverified` field is updated
   - `new_didverificationdate` is set

### 7.2 Monitor Plugin Execution

Using Plugin Trace Log:
1. Enable plugin tracing in environment settings
2. Navigate to Settings > Plugin Trace Log
3. Review execution logs for your plugin

### 7.3 Test Error Scenarios

- Invalid DID format (should throw error)
- Unreachable DID resolver (should handle gracefully)
- Missing required fields (should skip execution)

## Step 8: Enable Monitoring

### 8.1 Configure Application Insights

```csharp
// Add to plugin code if needed
using Microsoft.ApplicationInsights;

var telemetryClient = new TelemetryClient();
telemetryClient.TrackEvent("DIDVerification", 
    new Dictionary<string, string> { 
        { "did", did }, 
        { "result", isValid.ToString() } 
    });
```

### 8.2 Set Up Alerts

Create alerts in Azure Monitor:
- High error rate
- Performance degradation
- Failed DID verifications

## Step 9: Update did.json

Update the DID document with your actual environment details:

```json
{
  "@context": [
    "https://www.w3.org/ns/did/v1",
    "https://w3id.org/security/suites/ed25519-2020/v1"
  ],
  "id": "did:web:your-domain.com",
  "verificationMethod": [
    {
      "id": "did:web:your-domain.com#key-1",
      "type": "Ed25519VerificationKey2020",
      "controller": "did:web:your-domain.com",
      "publicKeyMultibase": "your-public-key"
    }
  ],
  "service": [
    {
      "id": "did:web:your-domain.com#dataverse",
      "type": "DataverseIdentityService",
      "serviceEndpoint": "https://your-org.crm.dynamics.com"
    }
  ]
}
```

## Step 10: Deploy to Production

### Pre-Production Checklist

- [ ] All tests passing in development
- [ ] Security review completed
- [ ] Performance testing done
- [ ] Backup of current environment
- [ ] Rollback plan documented
- [ ] Stakeholders notified

### Production Deployment

1. Schedule maintenance window
2. Export solution from development
3. Import to production
4. Verify plugin registration
5. Run smoke tests
6. Monitor for 24 hours

## Troubleshooting

### Common Issues

**Issue: Plugin not executing**
- Check plugin step registration
- Verify entity and message configuration
- Check security roles and permissions

**Issue: Managed identity authentication fails**
- Verify federated credential configuration
- Check Azure AD app registration
- Ensure Key Vault access policies are correct

**Issue: DID resolution fails**
- Check network connectivity from Dataverse
- Verify DID resolver endpoint
- Check for API rate limits

**Issue: Performance problems**
- Consider async execution for non-critical paths
- Implement caching for DID documents
- Optimize database queries

### Support

For additional help:
- Check plugin trace logs
- Review Azure Monitor metrics
- Contact support at wangdi@unhcr.org

## Rollback Procedure

If deployment fails:

1. Disable plugin step:
```bash
pac plugin disable --id {step-id}
```

2. Remove problematic assembly:
```bash
pac plugin delete --id {assembly-id}
```

3. Restore previous version from backup

4. Investigate and fix issues before retrying

## Next Steps

After successful deployment:

1. Monitor performance and errors
2. Gather user feedback
3. Plan incremental improvements
4. Update documentation as needed
5. Schedule regular security reviews

## References

- [Plugin Registration Tool Documentation](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/download-tools-nuget)
- [Managed Identity Setup Guide](https://learn.microsoft.com/en-us/power-platform/admin/set-up-managed-identity)
- [Plugin Best Practices](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/best-practices/)
