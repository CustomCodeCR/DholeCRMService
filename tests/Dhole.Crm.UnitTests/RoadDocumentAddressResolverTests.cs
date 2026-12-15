using Dhole.Crm.Application;

namespace Dhole.Crm.UnitTests;

[TestClass]
public sealed class RoadDocumentAddressResolverTests
{
    [TestMethod]
    public void Prefers_unique_billing_address()
    {
        Assert.AreEqual("Fiscal", RoadDocumentAddressResolver.Resolve([("WORK", "Office"), ("billing", " Fiscal ")]));
    }

    [TestMethod]
    public void Uses_work_address_if_no_billing()
    {
        Assert.AreEqual("Office", RoadDocumentAddressResolver.Resolve([("OTHER", "Other"), ("WORK", "Office")]));
    }

    [TestMethod]
    public void Does_not_guess_when_preferred_addresses_conflict()
    {
        Assert.AreEqual("", RoadDocumentAddressResolver.Resolve([("BILLING", "A"), ("BILLING", "B"), ("WORK", "C")]));
    }

    [TestMethod]
    public void Uses_single_other_or_identical_duplicates()
    {
        Assert.AreEqual("A", RoadDocumentAddressResolver.Resolve([("OTHER", "A"), ("OTHER", "A")]));
    }

    [TestMethod]
    public void Missing_and_ambiguous_other_addresses_are_pending()
    {
        Assert.AreEqual("", RoadDocumentAddressResolver.Resolve([]));
        Assert.AreEqual("", RoadDocumentAddressResolver.Resolve([("OTHER", " "), ("OTHER", " ")]));
        Assert.AreEqual("", RoadDocumentAddressResolver.Resolve([("OTHER", "A"), ("OTHER", "B")]));
    }
    [TestMethod]
    public void Document_address_contains_the_registered_geographic_fields()
    {
        var address = RoadDocumentAddressResolver.Compose("Test street", "Pavas", "San José", "San José", "10109", "CR");
        Assert.AreEqual("Test street, Pavas, San José, 10109, CR", address);
        Assert.AreEqual(address, RoadDocumentAddressResolver.Resolve([("WORK", address)]));
        Assert.AreEqual("Test street", RoadDocumentAddressResolver.Compose("Test street", null, null, null, null, null));
    }
}
