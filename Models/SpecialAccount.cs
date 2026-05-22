using ManagerBank.Enums;
using ManagerBank.Interfaces;

namespace ManagerBank.Models
{
    /// <summary>
    /// Special bank account with overdraft capability.
    /// - Transfer fee: 0.02%
    /// - Balance can go negative (overdraft)
    /// - Overdraft limit: 100,000,000 VND
    /// - Max withdraw/transaction: 200,000,000 VND
    /// - Max transfer/day: 300,000,000 VND
    /// - Max transactions/day: 50
    /// - Overdraft fee: 0.5% on negative balance
    /// </summary>
    public class SpecialAccount : BankAccount, IOverdraftable
    {
        private const double TRANSFER_FEE = 0.0002;           // 0.02%
        private const double MAX_WITHDRAW = 200000000;         // 200,000,000 VND
        private const double MAX_TRANSFER_DAY = 300000000;     // 300,000,000 VND/day
        private const int MAX_TXN_DAY = 50;
        private const double OVERDRAFT_LIMIT = 100000000;      // 100,000,000 VND
        private const double OVERDRAFT_FEE = 0.005;            // 0.5%

        // Override abstract properties
        public override AccountType Type => AccountType.Special;
        public override double TransferFeeRate => TRANSFER_FEE;
        public override double MinimumBalance => double.MinValue; // Can go negative
        public override double MaxWithdrawPerTransaction => MAX_WITHDRAW;
        public override double MaxTransferPerDay => MAX_TRANSFER_DAY;
        public override int MaxTransactionsPerDay => MAX_TXN_DAY;
        public override double MaxDepositPerTransaction => 0; // No limit

        // IOverdraftable
        public double OverdraftLimit => OVERDRAFT_LIMIT;
        public double OverdraftFeeRate => OVERDRAFT_FEE;

        /// <summary>
        /// Available Amount = Balance + Overdraft Limit
        /// </summary>
        public double AvailableAmount => Balance + OVERDRAFT_LIMIT;

        // Constructor
        public SpecialAccount(string accountNumber, string ownerName, double initialBalance)
            : base(accountNumber, ownerName, initialBalance) { }

        /// <summary>
        /// Withdraw from Special Account.
        /// - Can withdraw beyond balance up to overdraft limit
        /// - Available = Balance + 100M overdraft
        /// - Max per transaction: 200M
        /// </summary>
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than 0.");

            if (amount > MAX_WITHDRAW)
                throw new ArgumentException($"Max withdrawal per transaction: {MAX_WITHDRAW:N0} VND.");

            CheckDailyTransactionLimit();

            // Available = Balance + Overdraft Limit
            if (amount > AvailableAmount)
                throw new InvalidOperationException(
                    $"Exceeds overdraft limit. Available: {AvailableAmount:N0} VND " +
                    $"(Balance: {Balance:N0} + Overdraft: {OVERDRAFT_LIMIT:N0}).");

            Balance -= amount;
            IncrementDailyTransaction();
            RecordTransaction(TransactionType.Withdraw, amount, "Withdrawal");

            if (Balance < 0)
                Console.WriteLine($"  >> WARNING: Account is in overdraft! Balance: {Balance:N0} VND");

            Console.WriteLine($"  >> Withdrawal successful! New balance: {Balance:N0} VND");
        }

        /// <summary>
        /// Transfer from Special Account.
        /// - Fee: 0.02%
        /// - Can transfer with negative balance if within overdraft limit
        /// - Daily limit: 300M
        /// </summary>
        public override void Transfer(BankAccount toAccount, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than 0.");

            CheckDailyTransactionLimit();
            CheckDailyTransferLimit(amount);

            double fee = amount * TRANSFER_FEE;
            double totalDeduction = amount + fee;

            // Check against overdraft limit
            double balanceAfter = Balance - totalDeduction;
            if (balanceAfter < -OVERDRAFT_LIMIT)
                throw new InvalidOperationException(
                    $"Exceeds overdraft limit. Transfer: {amount:N0} + Fee: {fee:N0} = {totalDeduction:N0} VND. " +
                    $"Available: {AvailableAmount:N0} VND.");

            Balance -= totalDeduction;
            IncrementDailyTransaction();
            AddToDailyTransferTotal(amount);
            RecordTransaction(TransactionType.TransferOut, totalDeduction,
                $"Transfer to {toAccount.AccountNumber} | Amount: {amount:N0} | Fee: {fee:N0}");

            toAccount.Deposit(amount);

            if (Balance < 0)
                Console.WriteLine($"  >> WARNING: Account is in overdraft! Balance: {Balance:N0} VND");

            Console.WriteLine($"  >> Transfer successful! Fee: {fee:N0} VND. New balance: {Balance:N0} VND");
        }

        /// <summary>
        /// Applies 0.5% fee on negative balance.
        /// </summary>
        public void ApplyOverdraftFee()
        {
            if (Balance < 0)
            {
                double fee = Math.Abs(Balance) * OVERDRAFT_FEE;
                Balance -= fee;
                RecordTransaction(TransactionType.OverdraftFee, fee,
                    $"Overdraft fee ({OVERDRAFT_FEE * 100}% on {Math.Abs(Balance + fee):N0})");
                Console.WriteLine($"  >> Overdraft fee: -{fee:N0} VND. Balance: {Balance:N0} VND");

                if (Balance < -OVERDRAFT_LIMIT)
                    Console.WriteLine("  >> ALERT: Exceeded overdraft limit! Transactions locked.");
            }
            else
            {
                Console.WriteLine("  >> No overdraft fee (balance is positive).");
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("========= ACCOUNT INFORMATION =========");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Owner Name     : {OwnerName}");
            Console.WriteLine($"Account Type   : {Type}");
            Console.WriteLine($"Balance        : {Balance:N0} VND");
            Console.WriteLine($"Overdraft Limit: {OVERDRAFT_LIMIT:N0} VND");
            Console.WriteLine($"Available      : {AvailableAmount:N0} VND");
            Console.WriteLine("=======================================");
        }
    }
}
