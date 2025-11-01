namespace SakilaBackend.API.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public int StoreId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public int AddressId { get; set; }
        public string Active { get; set; } = "Y";
        public DateTime CreateDate { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}