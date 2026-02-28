using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Entities
{
    public class Expense : BaseEntity
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int? LoanId { get; set; }
        public Loan Loan { get; set; }
    }
}
