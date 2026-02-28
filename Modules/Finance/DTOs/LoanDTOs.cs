using System.ComponentModel.DataAnnotations;

namespace SmartFinance.API.Modules.Finance.DTOs;

public class CreateLoanDto
{
    [Required]
    [StringLength(100)]
    public string LenderName { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal TotalAmount { get; set; }

    [Required]
    public DateTime DueDate { get; set; }
}

public class UpdateLoanDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string LenderName { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal TotalAmount { get; set; }

    [Required]
    public DateTime DueDate { get; set; }
}

public class LoanResponseDto
{
    public int Id { get; set; }
    public string LenderName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal PaidAmount => TotalAmount - RemainingAmount;
    public decimal PaidPercentage => TotalAmount > 0 ? (PaidAmount / TotalAmount) * 100 : 0;
    public DateTime DueDate { get; set; }
    public bool IsOverdue => DueDate < DateTime.UtcNow && RemainingAmount > 0;
    public int PaymentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LoanSummaryDto
{
    public decimal TotalLoaned { get; set; }
    public decimal TotalRemaining { get; set; }
    public decimal TotalPaid { get; set; }
    public int ActiveLoanCount { get; set; }
    public int OverdueLoanCount { get; set; }
    public List<LoanResponseDto> OverdueLoans { get; set; }
}