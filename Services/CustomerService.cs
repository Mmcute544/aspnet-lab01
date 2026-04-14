using CustomerMangement.Api.Models;

namespace CustomerManagement.Api.Services
{
    public class CustomerService
    {
        private readonly List<Customer> _customers = new()
        {
            new Customer { Id = 1, Name = "Nguyen Minh Man", Email = "nmm5404ft.thpttv@gmail.com", Phone = "0123456789", RegisterDate = new DateTime(2026, 4, 14), Rank = CustomerRank.Diamond},
            new Customer { Id = 2, Name = "Tran Thi B", Email = "b.tran@email.com", Phone = "0912345678", RegisterDate = new DateTime(2023, 6, 20), Rank = CustomerRank.Gold },
            new Customer { Id = 3, Name = "Le Thi C", Email = "c.le@email.com", Phone = "0987654321", RegisterDate = new DateTime(2024, 2, 10), Rank = CustomerRank.Silver },
            new Customer { Id = 4, Name = "Nguyen Van D", Email = "d.pham@email.com", Phone = "0976543210", RegisterDate = new DateTime(2024, 4, 05), Rank = CustomerRank.Bronze }
        };

        public List<Customer> GetAllCustomers() => _customers;

        public object GetStats()
        {
            return new
            {
                TotalCustomer = _customers.Count,
                DiamondMembers = _customers.Count(c => c.Rank == CustomerRank.Diamond),
                PlatinumMembers = _customers.Count(c => c.Rank == CustomerRank.Platinum),
                GoldMembers = _customers.Count(c => c.Rank == CustomerRank.Gold),
                SilverMembers = _customers.Count(c => c.Rank == CustomerRank.Silver),
                BronzeMembers = _customers.Count(c => c.Rank == CustomerRank.Bronze)
            };
        }
    }
}