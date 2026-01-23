# Dataverse Plugin Code Review Checklist

Use this checklist when reviewing Dataverse plugins to ensure code quality, security, and best practices.

## Security Review

### Authentication & Authorization
- [ ] No hardcoded credentials, API keys, or secrets in code
- [ ] Uses managed identity for Azure resource access
- [ ] Proper role-based access control (RBAC) implemented
- [ ] Secure token acquisition and validation
- [ ] Service accounts use least privilege principle

### Input Validation
- [ ] All user inputs are validated
- [ ] DID format validation follows W3C specification
- [ ] Proper sanitization to prevent injection attacks
- [ ] Length limits enforced on text inputs
- [ ] Type checking for all parameters

### Data Protection
- [ ] Sensitive data encrypted at rest
- [ ] HTTPS used for all external communications
- [ ] SSL/TLS certificate validation enabled
- [ ] No logging of sensitive information (passwords, keys, PII)
- [ ] Proper data retention policies implemented

### Cryptography
- [ ] Uses industry-standard algorithms (Ed25519, RSA 2048+)
- [ ] No custom cryptographic implementations
- [ ] Keys stored in Azure Key Vault or similar
- [ ] Regular key rotation schedule defined
- [ ] Proper random number generation

## Code Quality

### Architecture
- [ ] Clear separation of concerns
- [ ] Single responsibility principle followed
- [ ] Minimal dependencies
- [ ] No circular dependencies
- [ ] Appropriate use of design patterns

### Error Handling
- [ ] All exceptions properly caught and handled
- [ ] Error messages don't expose sensitive information
- [ ] Proper use of tracing for debugging
- [ ] Graceful degradation on failures
- [ ] Retry logic for transient failures

### Performance
- [ ] Efficient database queries
- [ ] Proper use of async/await patterns
- [ ] No blocking calls on async methods
- [ ] Caching implemented where appropriate
- [ ] Resource disposal (using statements, IDisposable)

### Code Style
- [ ] Consistent naming conventions
- [ ] Meaningful variable and method names
- [ ] Proper XML documentation comments
- [ ] No commented-out code
- [ ] No unused variables or methods

## Dataverse Specific

### Plugin Registration
- [ ] Correct message and entity specified
- [ ] Appropriate pipeline stage (PreValidation, PreOperation, PostOperation)
- [ ] Synchronous vs. asynchronous correctly chosen
- [ ] Filtered attributes configured if applicable
- [ ] Plugin step execution order defined

### Context Handling
- [ ] IPluginExecutionContext properly obtained
- [ ] Input parameters validated before use
- [ ] Target entity checked for existence
- [ ] Proper handling of different message types
- [ ] Context depth checked if calling other operations

### Service Usage
- [ ] IOrganizationService obtained correctly
- [ ] Proper service factory usage
- [ ] User context vs. system context understood
- [ ] Service calls wrapped in try-catch
- [ ] Tracing service used for diagnostics

## Testing

### Unit Tests
- [ ] Core logic has unit tests
- [ ] Test coverage >= 80%
- [ ] Edge cases covered
- [ ] Error conditions tested
- [ ] Mock objects used appropriately

### Integration Tests
- [ ] Tests run against actual Dataverse environment
- [ ] Plugin registration validated
- [ ] End-to-end scenarios covered
- [ ] Performance tests conducted
- [ ] Tests are repeatable

## Documentation

### Code Documentation
- [ ] All public methods have XML comments
- [ ] Complex logic has inline comments
- [ ] Assumptions clearly documented
- [ ] Known limitations documented
- [ ] TODO items tracked

### External Documentation
- [ ] README.md present and complete
- [ ] Deployment guide provided
- [ ] Security considerations documented
- [ ] Configuration options explained
- [ ] Troubleshooting guide available

## Dependencies

### NuGet Packages
- [ ] All packages necessary (no unused dependencies)
- [ ] Packages from trusted sources
- [ ] No known vulnerabilities (checked with advisory database)
- [ ] Version pinning for production
- [ ] License compatibility verified

### Version Management
- [ ] .NET Framework version appropriate for Dataverse
- [ ] Package versions compatible with each other
- [ ] Update strategy defined
- [ ] Breaking changes reviewed

## Compliance

### Standards
- [ ] W3C DID specification followed (if applicable)
- [ ] GDPR compliance for PII handling
- [ ] Industry-specific regulations met
- [ ] Accessibility requirements considered
- [ ] Organization coding standards followed

### Audit & Monitoring
- [ ] Audit logging implemented
- [ ] Key operations logged
- [ ] Monitoring and alerting configured
- [ ] Performance metrics collected
- [ ] Log retention policy defined

## Deployment

### Pre-Deployment
- [ ] Code review completed
- [ ] Security scan passed
- [ ] All tests passing
- [ ] Documentation up to date
- [ ] Rollback plan documented

### Deployment Process
- [ ] Deployment guide followed
- [ ] Changes deployed to test environment first
- [ ] Smoke tests conducted
- [ ] Stakeholders notified
- [ ] Deployment timing appropriate

### Post-Deployment
- [ ] Monitoring active
- [ ] No errors in logs
- [ ] Performance metrics normal
- [ ] User feedback collected
- [ ] Lessons learned documented

## DID-Specific Checks

### DID Document
- [ ] Valid JSON-LD format
- [ ] Required fields present (@context, id, verificationMethod)
- [ ] Public keys properly formatted
- [ ] Service endpoints correctly configured
- [ ] Document resolves successfully

### DID Resolution
- [ ] Resolution endpoint accessible
- [ ] Timeout handling implemented
- [ ] Multiple resolvers considered for redundancy
- [ ] Caching strategy defined
- [ ] Resolution failures handled gracefully

### Credential Verification
- [ ] Signature verification implemented
- [ ] Timestamp validation included
- [ ] Revocation checking implemented
- [ ] Credential format validated
- [ ] Issuer trust established

## Review Sign-Off

### Reviewer Information
- **Reviewer Name**: ___________________________
- **Date**: ___________________________
- **Review Type**: [ ] Initial [ ] Follow-up [ ] Final

### Review Outcome
- [ ] **Approved**: Ready for deployment
- [ ] **Approved with Comments**: Minor changes needed, can proceed
- [ ] **Changes Required**: Must address issues before approval
- [ ] **Rejected**: Fundamental issues, requires redesign

### Comments
_________________________________________________
_________________________________________________
_________________________________________________

### Action Items
1. _________________________________________________
2. _________________________________________________
3. _________________________________________________

## References

- [Dataverse Plugin Best Practices](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/best-practices/)
- [W3C DID Core Specification](https://www.w3.org/TR/did-core/)
- [OWASP Secure Coding Practices](https://owasp.org/www-project-secure-coding-practices-quick-reference-guide/)
- [Microsoft Security Development Lifecycle](https://www.microsoft.com/en-us/securityengineering/sdl)
