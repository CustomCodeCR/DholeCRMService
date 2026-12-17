using Dhole.Crm.Domain;

namespace Dhole.Crm.UnitTests;

[TestClass]
public sealed class CrmOperationsIntegrationAccessPolicyTests
{
    [TestMethod]
    public void ServiceKeyNeedsBothNonEmptyMatchingSecrets()
    {
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasServiceKey(null, "key"));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasServiceKey("key", null));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasServiceKey("secret", "Secret"));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasServiceKey("secret", "secreT"));
        Assert.IsTrue(CrmOperationsIntegrationAccessPolicy.HasServiceKey(
            "long-explicit-internal-service-key", "long-explicit-internal-service-key"));
    }

    [TestMethod]
    public void AcceptanceProjectionRejectsHumanAndWildcardScopes()
    {
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasAcceptanceProjectionScope(["crm.account.read-all", "operations.case.read", "*"]));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.HasAcceptanceProjectionScope(null));
        Assert.IsTrue(CrmOperationsIntegrationAccessPolicy.HasAcceptanceProjectionScope(["dhole.crm.internal.operations-acceptance.read"]));
    }

    [TestMethod]
    public void InternalReaderRequiresActiveAuthIdentityAndCrmReadAll()
    {
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorized(false, ["crm.account.read-all"]));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorized(true, ["crm.account.read"]));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorized(true, []));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorized(true, null));
        Assert.IsTrue(CrmOperationsIntegrationAccessPolicy.IsAuthorized(
            true, ["operations.case.create", "CRM.ACCOUNT.READ-ALL"]));
    }
    [TestMethod]
    public void DedicatedAcceptanceScopeCannotBeUsedByArbitraryActors()
    {
        var scope = CrmOperationsIntegrationAccessPolicy.ReaderScope;
        Assert.IsTrue(CrmOperationsIntegrationAccessPolicy.IsAuthorizedReader(true, [scope], true));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorizedReader(true, [scope], false));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorizedReader(false, [scope], true));
        Assert.IsFalse(CrmOperationsIntegrationAccessPolicy.IsAuthorizedReader(true, ["crm.account.read"], true));
        Assert.IsTrue(CrmOperationsIntegrationAccessPolicy.IsAuthorizedReader(true, ["crm.account.read-all"], false));
    }
}
