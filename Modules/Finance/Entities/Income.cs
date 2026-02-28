using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Entities;

public class Income : BaseEntity
{
    public decimal Amount { get; set; }
    public string Source { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}
