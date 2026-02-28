using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Entities;

public class Loan : BaseEntity
{
    public string LenderName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public DateTime DueDate { get; set; }
    public ICollection<Expense> Payments { get; set; }
}
