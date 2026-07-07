namespace BankManagement.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccuntNumber { get; set;}
        public string AccountType {  get; set; }
        public decimal Balance {  get; set; }
        public int CustomerId {  get; set; }
        public Customer? customer { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]

        public ICollection<Transaction>? Transactions { get; set; }
           // = new List<Transaction>();

    }
}
