namespace BankManagement.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        
        [System.Text.Json.Serialization.JsonIgnore]

        public ICollection<Account>? Accounts { get; set; }
            //= new List<Account>();

        public ICollection<Loan>? Loans { get; set; }
           // = new List<Loan>();

    }
}
