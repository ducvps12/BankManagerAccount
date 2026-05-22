using ManagerBank.Enums;
using ManagerBank.Interfaces;

namespace ManagerBank.Models
{
    /// <summary>
    /// VIP bank account with premium features.
    /// - Transfer fee: FREE
    /// - Min balance after transaction: >= 0 VND
    /// - Max withdraw/transaction: 100,000,000 VND
    /// - No deposit limit
    /// - Max transfer/day: 500,000,000 VND
    /// - Unlimited transactions/day
    /// - Monthly interest: 0.1% of balance
    /// - No overdraft
    /// </summary>
    public class VipAccount : BankAccount, IInterestBearing
    {
        private const double TRANSFER_FEE = 0;              // Free
        private const double MIN_BAL = 0;                    // 0 VND
        private const double MAX_WITHDRAW = 100000000;       // 100,000,000 VND
        private const double MAX_TRANSFER_DAY = 500000000;   // 500,000,000 VND/day
        private const int MAX_TXN_DAY = -1;                  // Unlimited
        private const double INTEREST = 0.001;               // 0.1%

        // Override abstract properties
        public override AccountType Type => AccountType.VIP;
        public override double TransferFeeRate => TRANSFER_FEE;
        public override double MinimumBalance => MIN_BAL;
        public override double MaxWithdrawPerTransaction => MAX_WITHDRAW;
        public override double MaxTransferPerDay => MAX_TRANSFER_DAY;
        public override int MaxTransactionsPerDay => MAX_TXN_DAY;
        public override double MaxDepositPerTransaction => 0; // No limit

        // IInterestBearing
        public double InterestRate => INTEREST;

        // Constructor
        public VipAccount(string accountNumber, string ownerName, double initialBalance)
            : base(accountNumber, ownerName, initialBalance) { }

        /// <summary>
        /// Withdraw from VIP Account.
        /// - Cannot exceed max withdraw (100M)
        /// - Cannot withdraw more than balance
        /// </summary>
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than 0.");

            if (amount > MAX_WITHDRAW)
                throw new ArgumentException($"Max withdrawal per transaction: {MAX_WITHDRAW:N0} VND.");

            if (amount > Balance)
                throw new InvalidOperationException($"Insufficient balance. Current: {Balance:N0} VND.");

            Balance -= amount;
            IncrementDailyTransaction();
            RecordTransaction(TransactionType.Withdraw, amount, "Withdrawal");
            Console.WriteLine($"  >> Withdrawal successful! New balance: {Balance:N0} VND");
        }

        /// <summary>
        /// Transfer from VIP Account.
        /// - No fee
        /// - Cannot transfer more than balance
        /// - Daily limit: 500M
        /// </summary>
        public override void Transfer(BankAccount toAccount, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than 0.");

            CheckDailyTransferLimit(amount);

            if (amount > Balance)
                throw new InvalidOperationException($"Insufficient balance. Current: {Balance:N0} VND.");

            Balance -= amount;
            IncrementDailyTransaction();
            AddToDailyTransferTotal(amount);
            RecordTransaction(TransactionType.TransferOut, amount,
                $"Transfer to {toAccount.AccountNumber} | Amount: {amount:N0} | Fee: FREE");

            toAccount.Deposit(amount);
            Console.WriteLine($"  >> Transfer successful! No fee (VIP). New balance: {Balance:N0} VND");
        }

        /// <summary>
        /// Applies 0.1% monthly interest on current balance.
        /// </summary>
        public void ApplyMonthlyInterest()
        {
            if (Balance > 0)
            {
                double interest = Balance * INTEREST;
                Balance += interest;
                RecordTransaction(TransactionType.InterestCredit, interest,
                    $"Monthly interest ({INTEREST * 100}%)");
                Console.WriteLine($"  >> Interest applied: +{interest:N0} VND. Balance: {Balance:N0} VND");
            }
            else
            {
                Console.WriteLine("  >> No interest (balance <= 0).");
            }
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("========= ACCOUNT INFORMATION =========");
            Console.WriteLine($"Account Number : {AccountNumber}");
            Console.WriteLine($"Owner Name     : {OwnerName}");
            Console.WriteLine($"Account Type   : {Type}");
            Console.WriteLine($"Balance        : {Balance:N0} VND");
            Console.WriteLine($"Interest Rate  : {InterestRate * 100}%/month");
            Console.WriteLine("=======================================");
        }
    }
}
