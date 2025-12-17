using high_value_service.DTOs;
using high_value_service.Models;

namespace high_value_service.Services;

public interface ITransactionService
{
    Task<TransactionEvent?> GetTransactionById(string transactionId);
    Task<List<TransactionEvent>> GetAllTransactions();
    Task AddTransaction(FraudEvent fraudEvent, CancellationToken cancellationToken);
}