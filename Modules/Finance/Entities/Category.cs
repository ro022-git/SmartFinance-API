using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Shared;

namespace SmartFinance.API.Modules.Finance.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string Type { get; set; }

        public ICollection<Expense> Expenses { get; set; }


    }
}
