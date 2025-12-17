using large_electronics_service.Models;
using Microsoft.EntityFrameworkCore;

namespace large_electronics_service.Data;

public class LargeElectronicServiceContext : DbContext
{
    public LargeElectronicServiceContext(DbContextOptions<LargeElectronicServiceContext> options)
        : base(options)
    {
    }

    public DbSet<Rule> Rules => Set<Rule>();

    public DbSet<TransactionEvent> Transactions => Set<TransactionEvent>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Cohort> Cohorts => Set<Cohort>();
    public DbSet<Kyc> Kycs => Set<Kyc>();
    public DbSet<Audit> Audits => Set<Audit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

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
            .HasOne(t => t.Audit)
            .WithOne(a => a.Transaction)
            .HasForeignKey<Audit>(a => a.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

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