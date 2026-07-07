namespace BankManagement.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public int AccountId { get; set; }

        public string TransactionType { get; set; }
        // Deposit
        // Withdraw
        // Transfer

        public decimal Amount { get; set; }

        public string Description { get; set; }

        public DateTime TransactionDate { get; set; }
            = DateTime.UtcNow;

        // Navigation Property
        public Account? Account { get; set; }
    }

}

