using large_electronics_service.Models;

namespace large_electronics_service.Services;

public interface ITransactionService
{
    Task<TransactionEvent?> GetTransactionById(string transactionId);
    Task<List<TransactionEvent>> GetAllTransactions();
    Task AddTransaction(FraudEvent fraudEvent, CancellationToken cancellationToken);
}