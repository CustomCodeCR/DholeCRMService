using System.Text.RegularExpressions;
using Dhole.Crm.Domain;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Crm.Infrastructure.Persistence;

public sealed partial class CrmDbContext(DbContextOptions<CrmDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AccountChangeHistory> AccountChangeHistories => Set<AccountChangeHistory>();
    public DbSet<LeadChangeHistory> LeadChangeHistories => Set<LeadChangeHistory>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<LeadConversion> LeadConversions => Set<LeadConversion>();
    public DbSet<AccountAssignment> AccountAssignments => Set<AccountAssignment>();
    public DbSet<AccountViewerGrant> AccountViewerGrants => Set<AccountViewerGrant>();
    public DbSet<CastroFallasViewerGrant> CastroFallasViewerGrants => Set<CastroFallasViewerGrant>();
    public DbSet<AccountBenefitSettings> AccountBenefitSettings => Set<AccountBenefitSettings>();
    public DbSet<AccountPreferentialRate> AccountPreferentialRates => Set<AccountPreferentialRate>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<AccountContact> AccountContacts => Set<AccountContact>();
    public DbSet<LeadContact> LeadContacts => Set<LeadContact>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<LeadAddress> LeadAddresses => Set<LeadAddress>();
    public DbSet<ContactPreference> ContactPreferences => Set<ContactPreference>();
    public DbSet<MarketingConsent> MarketingConsents => Set<MarketingConsent>();
    public DbSet<AccountBusinessActivity> AccountBusinessActivities => Set<AccountBusinessActivity>();
    public DbSet<SalesPipeline> SalesPipelines => Set<SalesPipeline>();
    public DbSet<SalesPipelineStage> SalesPipelineStages => Set<SalesPipelineStage>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<OpportunityStageHistory> OpportunityStageHistories => Set<OpportunityStageHistory>();
    public DbSet<OpportunityContact> OpportunityContacts => Set<OpportunityContact>();
    public DbSet<OpportunityNegotiation> OpportunityNegotiations => Set<OpportunityNegotiation>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<ActivityParticipant> ActivityParticipants => Set<ActivityParticipant>();
    public DbSet<ActivityNote> ActivityNotes => Set<ActivityNote>();
    public DbSet<AccountRouteEvidence> AccountRouteEvidence => Set<AccountRouteEvidence>();
    public DbSet<AccountBusinessProfile> AccountBusinessProfiles => Set<AccountBusinessProfile>();
    public DbSet<AccountSpecificProcedure> AccountSpecificProcedures => Set<AccountSpecificProcedure>();
    public DbSet<CommercialAnalysis> CommercialAnalyses => Set<CommercialAnalysis>();
    public DbSet<CommercialAnalysisRoute> CommercialAnalysisRoutes => Set<CommercialAnalysisRoute>();
    public DbSet<CommercialAnalysisService> CommercialAnalysisServices => Set<CommercialAnalysisService>();
    public DbSet<CustomerTradeProfile> CustomerTradeProfiles => Set<CustomerTradeProfile>();
    public DbSet<OpportunityQuote> OpportunityQuotes => Set<OpportunityQuote>();
    public DbSet<OpportunityPricingRequest> OpportunityPricingRequests => Set<OpportunityPricingRequest>();
    public DbSet<AccountFollowupPolicy> AccountFollowupPolicies => Set<AccountFollowupPolicy>();
    public DbSet<Followup> Followups => Set<Followup>();
    public DbSet<FollowupHistory> FollowupHistories => Set<FollowupHistory>();
    public DbSet<FollowupInvitee> FollowupInvitees => Set<FollowupInvitee>();
    public DbSet<CrmReminder> Reminders => Set<CrmReminder>();
    public DbSet<CrmOutboxMessage> OutboxMessages => Set<CrmOutboxMessage>();
    public DbSet<CrmInboxMessage> InboxMessages => Set<CrmInboxMessage>();

    public DbSet<CreditProfile> CreditProfiles => Set<CreditProfile>();
    public DbSet<CreditCoverage> CreditCoverages => Set<CreditCoverage>();
    public DbSet<CreditContract> CreditContracts => Set<CreditContract>();
    public DbSet<CreditTermsHistory> CreditTermsHistory => Set<CreditTermsHistory>();
    public DbSet<CreditContractRenewal> CreditContractRenewals => Set<CreditContractRenewal>();
    public DbSet<CreditContractAmendment> CreditContractAmendments => Set<CreditContractAmendment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("crm");
        b.HasDbFunction(typeof(CaseAccountSearch).GetMethod(nameof(CaseAccountSearch.Translate))!)
            .HasName("translate").IsBuiltIn();
        ConfigureRecord<Account>(b, "crm_accounts");
        ConfigureRecord<AccountChangeHistory>(b, "crm_account_change_history");
        b.Entity<AccountChangeHistory>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.AccountId, x.CreatedAt });
            e.Property(x => x.ActionCode).HasMaxLength(24).IsRequired();
            e.Property(x => x.AreaCode).HasMaxLength(24).IsRequired();
            e.Property(x => x.ChangesJson).HasColumnType("jsonb").IsRequired();
        });
        ConfigureRecord<Lead>(b, "crm_leads");
        ConfigureRecord<LeadChangeHistory>(b, "crm_lead_change_history");
        b.Entity<LeadChangeHistory>(e =>
        {
            e.HasOne<Lead>().WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.LeadId, x.CreatedAt });
            e.Property(x => x.ActionCode).HasMaxLength(24).IsRequired();
            e.Property(x => x.AreaCode).HasMaxLength(24).IsRequired();
            e.Property(x => x.ChangesJson).HasColumnType("jsonb").IsRequired();
        });
        ConfigureRecord<LeadConversion>(b, "crm_lead_conversions");
        ConfigureRecord<AccountAssignment>(b, "crm_account_assignments");
        ConfigureRecord<Contact>(b, "crm_contacts");
        ConfigureRecord<Address>(b, "crm_addresses");
        ConfigureRecord<LeadAddress>(b, "crm_lead_addresses");
        ConfigureRecord<ContactPreference>(b, "crm_contact_preferences");
        ConfigureRecord<MarketingConsent>(b, "crm_marketing_consents");
        ConfigureRecord<AccountBusinessActivity>(b, "crm_account_business_activities");
        b.Entity<LeadContact>(e =>
        {
            e.ToTable("crm_lead_contacts");
            e.HasKey(x => new { x.LeadId, x.ContactId });
            e.HasOne<Lead>().WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RelationRole).HasMaxLength(60);
            e.HasIndex(x => x.ContactId);
            e.HasIndex(x => x.LeadId).IsUnique().HasFilter("is_primary = true AND active_to IS NULL");
        });
        b.Entity<AccountDivision>(e =>
        {
            e.ToTable("crm_account_divisions");
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.HasKey(x => x.Id);
            e.HasAlternateKey(x => new { x.AccountId, x.Id });
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.NormalizedName).HasMaxLength(120).IsRequired();
            e.HasIndex(x => new { x.AccountId, x.NormalizedName }).IsUnique();
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<AccountDivisionContact>(e =>
        {
            e.ToTable("crm_account_division_contacts");
            e.HasKey(x => new { x.AccountId, x.DivisionId, x.ContactId });
            e.HasOne<AccountDivision>().WithMany()
                .HasForeignKey(x => new { x.AccountId, x.DivisionId })
                .HasPrincipalKey(x => new { x.AccountId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AccountContact>().WithMany()
                .HasForeignKey(x => new { x.AccountId, x.ContactId }).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<AccountContact>(e =>
        {
            e.ToTable("crm_account_contacts");
            e.HasKey(x => new { x.AccountId, x.ContactId });
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.ContactId);
            e.HasIndex(x => new { x.AccountId, x.IsOperationsContact });
            e.HasIndex(x => x.AccountId).IsUnique()
                .HasFilter("is_primary = true AND active_to IS NULL");
        });

        b.Entity<Account>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(a => a.ParentAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => a.ParentAccountId);
            e.Property(x => x.DisplayName).HasMaxLength(220).IsRequired();
            e.Property(x => x.LegalName).HasMaxLength(220).IsRequired();
            e.Property(x => x.NormalizedTaxId).HasMaxLength(80);
            e.Property(x => x.TaxId).HasMaxLength(80);
            e.Property(x => x.CustomerTypeCode).HasMaxLength(10).IsRequired();
            e.Property(x => x.RelationshipTypeCode).HasMaxLength(256);
            e.Property(x => x.CategoryType).HasMaxLength(12);
            e.Property(x => x.CategoryCode).HasMaxLength(1);
            e.Property(x => x.QuoteDeliveryTarget).HasMaxLength(16).HasDefaultValue("seller");
            e.Property(x => x.QuoteDeliveryContactIdsJson).HasColumnType("jsonb").HasDefaultValueSql("'[]'::jsonb");
            e.HasIndex(x => new { x.CountryId, x.TaxIdTypeCode, x.NormalizedTaxId }).IsUnique()
              .HasFilter("normalized_tax_id IS NOT NULL AND archived_at IS NULL");
            e.HasIndex(x => x.ExecutiveUserId);
        });
        b.Entity<Lead>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(220);
            e.Property(x => x.SourceDetail).HasMaxLength(500);
            e.Property(x => x.InitialNotes).HasMaxLength(5000);
            e.Property(x => x.ContactEmail).HasMaxLength(254);
            e.HasIndex(x => x.ExecutiveUserId);
            e.HasIndex(x => x.ConvertedAccountId);
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.ConvertedAccountId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<LeadConversion>(e =>
        {
            e.HasIndex(x => x.LeadId).IsUnique();
            e.HasOne<Lead>().WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<AccountAssignment>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.AccountId).IsUnique().HasFilter("effective_to IS NULL");
        });
        ConfigureRecord<AccountViewerGrant>(b, "crm_account_viewer_grants");
        ConfigureRecord<CastroFallasViewerGrant>(b, "crm_castro_fallas_viewer_grants");
        b.Entity<CastroFallasViewerGrant>(e =>
        {
            e.HasIndex(x => x.UserId).IsUnique().HasFilter("revoked_at IS NULL");
        });
        ConfigureRecord<AccountBenefitSettings>(b, "crm_account_benefit_settings");
        ConfigureRecord<AccountPreferentialRate>(b, "crm_account_preferential_rates");
        b.Entity<AccountBenefitSettings>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.AccountId).IsUnique();
            e.Property(x => x.MiamiLclPlanCode).HasMaxLength(16);
            e.Property(x => x.Notes).HasMaxLength(2000);
        });
        b.Entity<AccountPreferentialRate>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.AccountId, x.Modality, x.IsActive });
            e.HasIndex(x => new { x.AccountId, x.SourceCostId });
            e.HasIndex(x => new { x.AccountId, x.ValidFrom, x.ValidUntil });
            e.Property(x => x.Modality).HasMaxLength(12);
            e.Property(x => x.LaneCode).HasMaxLength(32);
            e.Property(x => x.CarrierCode).HasMaxLength(80);
            e.Property(x => x.IncotermCode).HasMaxLength(3);
            e.Property(x => x.ChargeCode).HasMaxLength(32);
            e.Property(x => x.CustomChargeName).HasMaxLength(120);
            e.Property(x => x.RateType).HasMaxLength(24);
            e.Property(x => x.TierSalesJson).HasColumnType("jsonb");
            e.Property(x => x.Value).HasPrecision(18, 6);
            e.Property(x => x.MinimumCharge).HasPrecision(18, 6);
            e.Property(x => x.InsuranceCostPercent).HasPrecision(9, 6);
            e.Property(x => x.InsuranceSalePercent).HasPrecision(9, 6);
            e.Property(x => x.EquipmentCodes).HasColumnType("text[]");
            e.Property(x => x.PolCodes).HasColumnType("text[]");
            e.Property(x => x.PoeCodes).HasColumnType("text[]");
            e.Property(x => x.PodCodes).HasColumnType("text[]");
            e.Property(x => x.ServiceCodes).HasColumnType("text[]");
            e.Property(x => x.CurrencyCode).HasMaxLength(3);
            e.Property(x => x.UnitCode).HasMaxLength(32);
            e.Property(x => x.EquipmentCode).HasMaxLength(80);
            e.Property(x => x.OriginCode).HasMaxLength(80);
            e.Property(x => x.DestinationCode).HasMaxLength(80);
            e.Property(x => x.Notes).HasMaxLength(2000);
        });
        b.Entity<AccountViewerGrant>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.AccountId, x.UserId }).IsUnique().HasFilter("revoked_at IS NULL");
            e.HasIndex(x => x.UserId);
        });
        b.Entity<Contact>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(220);
            e.Property(x => x.FirstName).HasMaxLength(120);
            e.Property(x => x.LastName).HasMaxLength(120);
            e.Property(x => x.Email).HasMaxLength(254);
            e.HasIndex(x => x.Email);
        });
        b.Entity<Address>(e =>
        {
            e.Property(x => x.CountryCode).HasMaxLength(2);
            e.Property(x => x.Admin1Code).HasMaxLength(160);
            e.Property(x => x.Admin1Name).HasMaxLength(160);
            e.Property(x => x.Admin2Code).HasMaxLength(160);
            e.Property(x => x.Admin2Name).HasMaxLength(160);
            e.Property(x => x.Admin3Code).HasMaxLength(160);
            e.Property(x => x.Admin3Name).HasMaxLength(160);
            e.Property(x => x.PostalCode).HasMaxLength(32);
            e.HasIndex(x => new { x.CountryCode, x.Admin1Code });
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<LeadAddress>(e =>
        {
            e.Property(x => x.AddressType).HasMaxLength(40);
            e.Property(x => x.CountryCode).HasMaxLength(2);
            e.Property(x => x.Admin1Code).HasMaxLength(160);
            e.Property(x => x.Admin1Name).HasMaxLength(160);
            e.Property(x => x.Admin2Code).HasMaxLength(160);
            e.Property(x => x.Admin2Name).HasMaxLength(160);
            e.Property(x => x.Admin3Code).HasMaxLength(160);
            e.Property(x => x.Admin3Name).HasMaxLength(160);
            e.Property(x => x.PostalCode).HasMaxLength(32);
            e.Property(x => x.LocationLatitude).HasPrecision(9, 6);
            e.Property(x => x.LocationLongitude).HasPrecision(9, 6);
            e.HasOne<Lead>().WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.LeadId);
        });
        b.Entity<ContactPreference>(e =>
        {
            e.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.ContactId).IsUnique();
        });
        b.Entity<MarketingConsent>(e =>
        {
            e.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.ContactId, x.Channel, x.Purpose, x.CapturedAt });
        });
        b.Entity<AccountBusinessActivity>(e =>
        {
            e.HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.AccountId, x.ActivityCode }).IsUnique();
        });
        ConfigureCommercialModel(b);
        ConfigureFollowups(b);
        ConfigurePricingModel(b);
        ConfigureFinance(b);
        foreach (var t in b.Model.GetEntityTypes())
        {
            foreach (var prop in t.GetProperties())
                prop.SetColumnName(ToSnake(prop.Name));
            foreach (var key in t.GetKeys()) key.SetName("pk_" + t.GetTableName() + "_" + string.Join("_", key.Properties.Select(p => ToSnake(p.Name))));
            foreach (var idx in t.GetIndexes())
                idx.SetDatabaseName("ix_" + t.GetTableName() + "_" + string.Join("_", idx.Properties.Select(p => ToSnake(p.Name))));
        }
    }
    private static void ConfigureRecord<T>(ModelBuilder b, string name) where T : CrmRecord
    {
        b.Entity<T>(e =>
        {
            e.ToTable(name);
            e.HasKey(x => x.Id);
            e.Property(x => x.RowVersion).IsConcurrencyToken();
            e.Property(x => x.CreatedAt).HasColumnType("timestamp with time zone");
            e.Property(x => x.UpdatedAt).HasColumnType("timestamp with time zone");
        });
    }
    private static string ToSnake(string name) => Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
}
