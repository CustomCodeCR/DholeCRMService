using Dhole.Crm.Domain;

namespace Dhole.Crm.UnitTests;

[TestClass]
public sealed class AccountCategoryPolicyTests
{
    [TestMethod]
    [DataRow("CUSTOMER", "A", "D")]
    [DataRow("CUSTOMER", "B", "D")]
    [DataRow("NVOCC", "A", "B")]
    [DataRow("LITTLE", "A", "A")]
    public void Unprivileged_creation_ignores_client_supplied_category(
        string kind, string submitted, string expected) =>
        Assert.AreEqual(expected, AccountCategoryPolicy.ResolveOnCreate(kind, submitted, false));

    [TestMethod]
    [DataRow("Consignee", false)]
    [DataRow("Shipper", false)]
    [DataRow("Notify", false)]
    [DataRow("Proveedor", false)]
    [DataRow("Competidor", false)]
    [DataRow("Colaborador", false)]
    [DataRow("Agente", false)]
    [DataRow("Transportista", false)]
    [DataRow("Otro", false)]
    [DataRow("Consignee, Shipper, Notify, Proveedor", false)]
    [DataRow("Cliente antiguo", false)]
    [DataRow(null, false)]
    [DataRow("Cliente", true)]
    [DataRow("Cliente, Shipper", true)]
    [DataRow("Proveedor, cLiEnTe ", true)]
    public void Category_validation_follows_the_exact_customer_relationship_code(string? relationships, bool expected)
    {
        Assert.AreEqual(expected, AccountCategoryPolicy.HasCustomerRelationship(relationships));
        Assert.AreEqual(!expected, AccountCategoryPolicy.ValidForRelationship("NVOCC", null, relationships));
        Assert.AreEqual(!expected, AccountCategoryPolicy.ValidForRelationship("NVOCC", "", relationships));
        Assert.AreEqual(!expected, AccountCategoryPolicy.ValidForRelationship("NVOCC", "D", relationships));
        Assert.IsTrue(AccountCategoryPolicy.ValidForRelationship("NVOCC", "A", relationships));
        Assert.IsFalse(AccountCategoryPolicy.ValidForRelationship("WRONG", null, relationships));
    }

    [TestMethod]
    public void Explicit_scope_allows_valid_category_assignment()
    {
        Assert.AreEqual("B", AccountCategoryPolicy.ResolveOnCreate("CUSTOMER", "B", true));
        Assert.IsTrue(AccountCategoryPolicy.Valid("CUSTOMER", "B"));
        Assert.IsFalse(AccountCategoryPolicy.Valid("CUSTOMER", ""));
        Assert.IsFalse(AccountCategoryPolicy.Valid("NVOCC", "D"));
        Assert.IsFalse(AccountCategoryPolicy.Valid("WRONG", "A"));
    }

    [TestMethod]
    public void Update_without_scope_cannot_change_category_or_account_kind()
    {
        Assert.IsTrue(AccountCategoryPolicy.CanUpdate("CUSTOMER", "D", "CUSTOMER", "D", false));
        Assert.IsFalse(AccountCategoryPolicy.CanUpdate("CUSTOMER", "D", "CUSTOMER", "A", false));
        Assert.IsFalse(AccountCategoryPolicy.CanUpdate("CUSTOMER", "D", "NVOCC", "B", false));
        Assert.IsTrue(AccountCategoryPolicy.CanUpdate("CUSTOMER", "D", "CUSTOMER", "A", true));
    }
}
