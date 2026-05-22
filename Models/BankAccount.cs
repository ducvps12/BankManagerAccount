using ManagerBank.Enums;

namespace ManagerBank.Models
{
    /// <summary>
    /// Abstract base class representing a bank account.
    /// Contains common properties and methods shared by all account types.
    /// Child classes override Withdraw() and Transfer() for polymorphism.
    /// </summary>
    public abstract class BankAccount
    {
        // === Private fields (Encapsulation) ===
        private string _accountNumber = null!;
        private string _ownerName = null!;
        private double _balance;
        private List<Transaction> _transactionHistory;
        private int _dailyTransactionCount;
        private double _dailyTransferTotal;
        private DateTime _lastTransactionDate;

        // === Properties ===
        public string AccountNumber
        {
            get => _accountNumber;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Account number cannot be empty.");
                _accountNumber = value;
            }
        }

        public string OwnerName
        {
            get => _ownerName;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Owner name cannot be empty.");
                _ownerName = value;
            }
        }

        public double Balance
        {
            get => _balance;
            protected set => _balance = value;
        }

        public List<Transaction> TransactionHistory => _transactionHistory;

        // === Abstract properties (Polymorphism) ===
        public abstract AccountType Type { get; }
        public abstract double TransferFeeRate { get; }
        public abstract double MinimumBalance { get; }
        public abstract double MaxWithdrawPerTransaction { get; }
        public abstract double MaxTransferPerDay { get; }
        public abstract int MaxTransactionsPerDay { get; }
        public abstract double MaxDepositPerTransaction { get; }

        // === Constructor ===
        protected BankAccount(string accountNumber, string ownerName, double initialBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;

            if (initialBalance < 0)
                throw new ArgumentException("Initial balance cannot be negative.");

            _balance = initialBalance;
            _transactionHistory = new List<Transaction>();
            _dailyTransactionCount = 0;
            _dailyTransferTotal = 0;
            _lastTransactionDate = DateTime.Today;

            // Record initial deposit
            if (initialBalance > 0)
            {
                _transactionHistory.Add(new Transaction(
                    TransactionType.Deposit, initialBalance, _balance, "Initial deposit"));
            }
        }

        // === Daily limit tracking ===
        private void ResetDailyCountersIfNeeded()
        {
            if (_lastTransactionDate.Date != DateTime.Today)
            {
                _dailyTransactionCount = 0;
                _dailyTransferTotal = 0;
                _lastTransactionDate = DateTime.Today;
            }
        }

        protected void CheckDailyTransactionLimit()
        {
            ResetDailyCountersIfNeeded();
            if (MaxTransactionsPerDay > 0 && _dailyTransactionCount >= MaxTransactionsPerDay)
                throw new InvalidOperationException(
                    $"Daily transaction limit reached ({MaxTransactionsPerDay} transactions/day).");
        }

        protected void CheckDailyTransferLimit(double amount)
        {
            ResetDailyCountersIfNeeded();
            if (_dailyTransferTotal + amount > MaxTransferPerDay)
                throw new InvalidOperationException(
                    $"Daily transfer limit exceeded. Remaining: {(MaxTransferPerDay - _dailyTransferTotal):N0} VND.");
        }

        protected void IncrementDailyTransaction()
        {
            ResetDailyCountersIfNeeded();
            _dailyTransactionCount++;
        }

        protected void AddToDailyTransferTotal(double amount)
        {
            ResetDailyCountersIfNeeded();
            _dailyTransferTotal += amount;
        }

        // === Core operations ===

        /// <summary>
        /// Deposits money into the account. Common validation in base class.
        /// </summary>
        public virtual void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than 0.");

            if (MaxDepositPerTransaction > 0 && amount > MaxDepositPerTransaction)
                throw new ArgumentException(
                    $"Maximum deposit per transaction is {MaxDepositPerTransaction:N0} VND.");

            CheckDailyTransactionLimit();

            _balance += amount;
            IncrementDailyTransaction();

            _transactionHistory.Add(new Transaction(
                TransactionType.Deposit, amount, _balance, "Deposit"));

            Console.WriteLine($"  >> Deposit successful! New balance: {_balance:N0} VND");
        }

        /// <summary>
        /// Withdraw - MUST be overridden by child classes (Polymorphism).
        /// </summary>
        public abstract void Withdraw(double amount);

        /// <summary>
        /// Transfer - MUST be overridden by child classes (Polymorphism).
        /// </summary>
        public abstract void Transfer(BankAccount toAccount, double amount);

        /// <summary>
        /// Records a transaction in history.
        /// </summary>
        protected void RecordTransaction(TransactionType type, double amount, string description)
        {
            _transactionHistory.Add(new Transaction(type, amount, _balance, description));
        }

        /// <summary>
        /// Displays account information.
        /// </summary>
        public virtual void DisplayInfo()
        {
            Console.WriteLine("========= ACCOUNT INFORMATION =========");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Owner Name     : {OwnerName}");
            Console.WriteLine($"Account Type   : {Type}");
            Console.WriteLine($"Balance        : {Balance:N0} VND");
            Console.WriteLine("=======================================");
        }

        /// <summary>
        /// Displays transaction history.
        /// </summary>
        public void DisplayTransactionHistory()
        {
            Console.WriteLine($"\n--- Transaction History for {AccountNumber} ({OwnerName}) ---");
            if (_transactionHistory.Count == 0)
            {
                Console.WriteLine("  No transactions recorded.");
            }
            else
            {
                foreach (var transaction in _transactionHistory)
                {
                    Console.WriteLine(transaction);
                }
            }
            Console.WriteLine("--- End of History ---\n");
        }
    }
}
