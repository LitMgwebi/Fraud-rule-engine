using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class Cohort
{
    [Key]
    public required Guid CustomerId { get; set; }
    public int Stars { get; set; }
}