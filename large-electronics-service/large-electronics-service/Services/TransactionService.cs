using large_electronics_service.Data;
using large_electronics_service.Models;
using Microsoft.EntityFrameworkCore;

namespace large_electronics_service.Services;

public class TransactionService(LargeElectronicServiceContext _db, ILogger<TransactionService> _logger): ITransactionService
{

    public async Task<List<TransactionEvent>> GetAllTransactions()
    {
        try
        {
            List<TransactionEvent> transaction = await _db.Transactions
                .OrderBy(i => i.TransactionId)
                .ToListAsync();

            return transaction;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get fraud events");
            throw;
        }
    }
    
    public async Task<TransactionEvent?> GetTransactionById(string transactionId)
    {
        try
        {
            var transaction = await _db.Transactions
                .AsNoTracking()
                .Include(t => t.Account)
                .Include(t => t.Merchant)
                .Include(t => t.Customer)
                    .ThenInclude(c => c.Cohort)
                .Include(t => t.Customer)
                    .ThenInclude(c => c.Kyc)
                .Include(t => t.Audit)
                .Where(a => a.TransactionId == transactionId)
                .FirstOrDefaultAsync();

            return transaction;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get message");
            throw;
        }
        
    }

    public async Task AddTransaction(FraudEvent fraudEvent, CancellationToken ct)
    {
        var transaction = fraudEvent.Transaction;
        if (transaction is null)
        {
            return;
        }
        
        var transactionId = transaction.TransactionId;
        
        try
        {
            if (!await IdempotencyChecks(ct, transactionId))
            {
                _logger.LogInformation(
                    "Transaction {TransactionId} already persisted. Skipping.",
                    transactionId
                );
                return;
            }

            await PrepareReferenceData(fraudEvent, transaction, ct);

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation(
                "FraudEvent persisted successfully |  TxnId={TransactionId}",
                transactionId
            );
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Failed to persist FraudEvent |  TxnId={TransactionId}",
                transactionId
            );
        }
    }

    private async Task<bool> IdempotencyChecks(
        CancellationToken ct,
        string transactionId)
    {
        if (await _db.Transactions.AnyAsync(t => t.TransactionId == transactionId, ct))
            return false;

        return true;
    }
    
    private async Task PrepareReferenceData(FraudEvent fraudEvent, TransactionEvent tx, CancellationToken ct)
    {
        // ---------- RULE MAPPING ----------
        tx.IsFlagged = true;
        tx.RuleId = fraudEvent.Rule?.RuleId;
        tx.RuleVersion = fraudEvent.Rule?.RuleVersion;
        tx.RuleSeverity = fraudEvent.Rule?.Severity;
        tx.RuleDescription = fraudEvent.Rule?.Description;
        tx.RuleReason = fraudEvent.Reason;
        tx.FlaggedAt = fraudEvent.FlaggedAt;

        // ---------- AUDIT MAPPING ----------
        tx.Audit = new Audit
        {
            TransactionId = tx.TransactionId,
            ProcessedBy = fraudEvent.Audit?.ProcessedBy ?? "high-value-service",
            ProcessedAt = fraudEvent.Audit?.ProcessedAt ?? DateTime.UtcNow
        };

        // ---------- CUSTOMER ----------
        var customer = tx.Customer;
        if (customer != null)
        {
            if (customer.Cohort != null)
                customer.Cohort.CustomerId = customer.CustomerId;

            if (customer.Kyc != null)
                customer.Kyc.CustomerId = customer.CustomerId;

            var customerExists = await _db.Customers
                .AsNoTracking()
                .AnyAsync(c => c.CustomerId == customer.CustomerId, ct);

            if (customerExists)
                _db.Customers.Attach(customer);
            else
                _db.Customers.Add(customer);
        }
    }
}