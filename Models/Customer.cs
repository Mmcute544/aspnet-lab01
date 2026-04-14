namespace CustomerMangement.Api.Models
{
    public enum CustomerRank {Bronze, Silver, Gold, Platinum, Diamond}
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "" ;
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime RegisterDate { get; set; }
        public CustomerRank Rank { get; set; } = CustomerRank.Bronze;
    }
}