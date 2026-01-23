# Dataverse DID (Decentralized Identifier) Plugin

This repository contains a Microsoft Dataverse plugin implementation for integrating Decentralized Identifiers (DIDs) with Power Platform applications.

## Overview

Decentralized Identifiers (DIDs) are W3C standard globally unique identifiers that enable verifiable, self-sovereign digital identity. This plugin enables Dataverse to:

- Verify DID credentials
- Resolve DID documents
- Integrate with Microsoft Entra Verified ID
- Manage decentralized identity attributes in business processes

## DID Document Structure

The `swangdi/did.json` file contains a W3C-compliant DID document with:

- **@context**: JSON-LD contexts for DIDs and cryptographic suites
- **id**: The DID identifier (using did:web method)
- **verificationMethod**: Public key information for cryptographic verification
- **authentication**: Keys that can be used for authentication
- **assertionMethod**: Keys that can be used for assertions/credentials
- **service**: Service endpoints for identity operations

## Architecture

### Components

1. **DID Document** (`swangdi/did.json`): The core DID document following W3C standards
2. **Dataverse Plugin**: C# plugin code that integrates DID verification into Dataverse
3. **Managed Identity**: Secure authentication to Azure resources without storing credentials

### Integration Points

- **Microsoft Entra Verified ID**: For issuing and verifying credentials
- **Azure Key Vault**: Secure storage of cryptographic keys
- **Dataverse**: Core data platform for business logic

## Plugin Features

### Security Best Practices

✅ Uses managed identities for Azure authentication  
✅ No hardcoded credentials or secrets  
✅ Follows principle of least privilege  
✅ Implements secure token acquisition  
✅ Validates all DID inputs  
✅ Uses Ed25519 cryptographic signatures  

### Functionality

- **DID Resolution**: Resolve DIDs to their documents
- **Credential Verification**: Verify verifiable credentials
- **Identity Validation**: Validate identity claims against DID documents
- **Audit Logging**: Track all identity operations

## Usage

### Prerequisites

- Microsoft Dataverse environment
- Azure Active Directory (Entra ID)
- Managed Identity configured for the plugin
- Microsoft Entra Verified ID (optional, for full credential flow)

### Installation

1. Register the managed identity in Azure AD
2. Configure federated credentials
3. Deploy the plugin assembly to Dataverse
4. Register the plugin for appropriate events (Create, Update, etc.)

### Configuration

Configure the service endpoint in `did.json`:

```json
"service": [
  {
    "id": "did:web:yourdomain.com#dataverse",
    "type": "DataverseIdentityService",
    "serviceEndpoint": "https://your-org.crm.dynamics.com"
  }
]
```

## Development

### Plugin Event Pipeline

Plugins execute at various stages in the Dataverse event pipeline:

- **PreValidation**: Before security checks
- **PreOperation**: Before core database operation
- **PostOperation**: After operation, within transaction

### Sample Code Pattern

```csharp
public class DIDVerificationPlugin : IPlugin
{
    public void Execute(IServiceProvider serviceProvider)
    {
        // Get execution context
        var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
        
        // Use managed identity for secure authentication
        // Verify DID credentials
        // Update Dataverse records based on verification
    }
}
```

## Security Considerations

### Threats Mitigated

- **Credential Theft**: Managed identity eliminates stored secrets
- **Man-in-the-Middle**: HTTPS and cryptographic verification
- **Replay Attacks**: Nonce and timestamp validation
- **Unauthorized Access**: Role-based access control

### Best Practices

1. **Never store private keys in code or configuration**
2. **Always validate DID documents before trusting**
3. **Use managed identity for all Azure resource access**
4. **Implement proper error handling and logging**
5. **Follow W3C DID specifications strictly**
6. **Regularly rotate cryptographic keys**

## Testing

### Unit Tests

Test key plugin functionality:
- DID document parsing
- Signature verification
- Credential validation
- Error handling

### Integration Tests

Test with real Dataverse environment:
- Plugin registration
- Event triggering
- Managed identity authentication
- End-to-end credential flow

## Resources

- [W3C DID Specification](https://www.w3.org/TR/did-core/)
- [Microsoft Entra Verified ID](https://learn.microsoft.com/en-us/entra/verified-id/)
- [Dataverse Plugins](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/plug-ins)
- [Managed Identity for Dataverse](https://learn.microsoft.com/en-us/power-platform/admin/set-up-managed-identity)

## License

[Specify your license here]

## Contributing

[Specify contribution guidelines]

## Support

For issues or questions, please contact [wangdi@unhcr.org](mailto:wangdi@unhcr.org)
