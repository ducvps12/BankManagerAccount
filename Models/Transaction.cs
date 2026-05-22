using ManagerBank.Enums;

namespace ManagerBank.Models
{
    /// <summary>
    /// Represents a single transaction record for a bank account.
    /// </summary>
    public class Transaction
    {
        private static int _nextId = 1;

        public int TransactionId { get; }
        public TransactionType TransactionType { get; }
        public double Amount { get; }
        public DateTime TransactionDate { get; }
        public double BalanceAfterTransaction { get; }
        public string Description { get; }

        // Constructor
        public Transaction(TransactionType type, double amount, double balanceAfter, string description = "")
        {
            TransactionId = _nextId++;
            TransactionType = type;
            Amount = amount;
            TransactionDate = DateTime.Now;
            BalanceAfterTransaction = balanceAfter;
            Description = description;
        }

        public override string ToString()
        {
            return $"  [#{TransactionId}] {TransactionDate:dd/MM/yyyy HH:mm:ss} | " +
                   $"{TransactionType,-14} | Amount: {Amount,15:N0} VND | " +
                   $"Balance: {BalanceAfterTransaction,15:N0} VND | {Description}";
        }
    }
}
