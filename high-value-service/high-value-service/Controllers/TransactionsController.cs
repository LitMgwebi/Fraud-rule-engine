using high_value_service.Models;
using high_value_service.Services;
using Microsoft.AspNetCore.Mvc;

namespace high_value_service.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController(ITransactionService transactionService): ControllerBase
{
    [HttpGet("index")]
    public async Task<ActionResult<List<TransactionEvent>>> GetAllTransactions()
    {
        try
        {
            var response = await transactionService.GetAllTransactions();
            return Ok(response);   
        } catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    
    [HttpGet("details")]
    public async Task<ActionResult<TransactionEvent>> GetTransaction(string transactionId)
    {
        try
        {
            var response = await transactionService.GetTransactionById(transactionId);
            return Ok(response);   
        } catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}