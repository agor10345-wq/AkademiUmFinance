using System.Collections.Generic;

namespace AkademiUmFinance.Models
{
    public class CenterDatabase
    {
        public List<FinancialOperation> Operations { get; set; } = new();
        public List<Child> Children { get; set; } = new();
        public List<AppUser> Users { get; set; } = new();
        public List<Employee> Employees { get; set; } = new();
    }
}
