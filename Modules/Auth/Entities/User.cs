using SmartFinance.API.Modules.Finance.Entities;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Auth.Entities;

public class User : BaseEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; } = "User";

    public ICollection<Income>? Incomes { get; set; }
    public ICollection<Expense>? Expenses { get; set; }
    public ICollection<Loan>? Loans { get; set; }
    public ICollection<Category>? Categories { get; set; }
}
