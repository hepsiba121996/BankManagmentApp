namespace BankManagement.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

        public int CustomerId { get; set; }

        public string LoanType { get; set; }
        // Home Loan
        // Personal Loan
        // Vehicle Loan
        // Education Loan

        public decimal Amount { get; set; }

        public decimal InterestRate { get; set; }

        public int TenureMonths { get; set; }

        public string LoanStatus { get; set; }
        // Pending
        // Approved
        // Rejected

        public DateTime AppliedDate { get; set; }
            //= DateTime.UtcNow;

        public DateTime? ApprovedDate { get; set; }

        // Navigation Property
        public Customer? Customer { get; set; }

    }
}
