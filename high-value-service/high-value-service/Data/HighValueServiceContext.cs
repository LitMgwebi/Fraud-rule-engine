using high_value_service.Models;
using Microsoft.EntityFrameworkCore;

namespace high_value_service.Data;

public class HighValueServiceContext: DbContext
{
    public HighValueServiceContext(DbContextOptions<HighValueServiceContext> options)
        : base(options) { }

    public DbSet<FraudEvent> FraudEvents => Set<FraudEvent>();
    public DbSet<Rule> Rules => Set<Rule>();

    public DbSet<TransactionEvent> Transactions => Set<TransactionEvent>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Cohort> Cohorts => Set<Cohort>();
    public DbSet<Kyc> Kycs => Set<Kyc>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // -----------------------
        // FraudEvent
        // -----------------------
        modelBuilder.Entity<FraudEvent>()
            .HasKey(f => f.EventId);

        modelBuilder.Entity<FraudEvent>()
            .HasOne(f => f.Rule)
            .WithOne()
            .HasForeignKey<Rule>("EventId");

        modelBuilder.Entity<FraudEvent>()
            .HasOne(f => f.Transaction)
            .WithOne()
            .HasForeignKey<TransactionEvent>("EventId");

        // -----------------------
        // Rule
        // -----------------------
        modelBuilder.Entity<Rule>()
            .HasKey(r => r.RuleId);

        // -----------------------
        // Transaction
        // -----------------------
        modelBuilder.Entity<TransactionEvent>()
            .HasKey(t => t.TransactionId);

        modelBuilder.Entity<TransactionEvent>()
            .HasIndex(t => t.TransactionId)
            .IsUnique();

        modelBuilder.Entity<TransactionEvent>()
            .HasOne(t => t.Account)
            .WithOne()
            .HasForeignKey<Account>("TransactionId");

        modelBuilder.Entity<TransactionEvent>()
            .HasOne(t => t.Merchant)
            .WithOne()
            .HasForeignKey<Merchant>("TransactionId");

        modelBuilder.Entity<TransactionEvent>()
            .HasOne(t => t.Customer)
            .WithOne()
            .HasForeignKey<Customer>("TransactionId");

        // -----------------------
        // Customer
        // -----------------------
        modelBuilder.Entity<Customer>()
            .HasKey("CustomerId");

        modelBuilder.Entity<Customer>()
            .HasOne(c => c.Cohort)
            .WithOne()
            .HasForeignKey<Cohort>("CustomerId");

        modelBuilder.Entity<Customer>()
            .HasOne(c => c.Kyc)
            .WithOne()
            .HasForeignKey<Kyc>("CustomerId");

        // -----------------------
        // Account
        // -----------------------
        modelBuilder.Entity<Account>()
            .HasKey("TransactionId");

        // -----------------------
        // Merchant
        // -----------------------
        modelBuilder.Entity<Merchant>()
            .HasKey("TransactionId");

        // -----------------------
        // Cohort
        // -----------------------
        modelBuilder.Entity<Cohort>()
            .HasKey("CustomerId");

        // -----------------------
        // Kyc
        // -----------------------
        modelBuilder.Entity<Kyc>()
            .HasKey("CustomerId");
    }
}