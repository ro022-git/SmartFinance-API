using System.ComponentModel.DataAnnotations;

namespace SmartFinance.API.Modules.Finance.DTOs;

public class CreateExpenseDto
{
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(200)]
    public string Description { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public int? LoanId { get; set; }
}

public class UpdateExpenseDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(200)]
    public string Description { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public int? LoanId { get; set; }
}

public class ExpenseResponseDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public int? LoanId { get; set; }
    public string LoanName { get; set; }
    public DateTime CreatedAt { get; set; }
}
