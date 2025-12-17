using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class Cohort
{
    public string CustomerId { get; set; } = default!;
    public int Stars { get; set; }
}