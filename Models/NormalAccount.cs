using ManagerBank.Enums;

namespace ManagerBank.Models
{
    /// <summary>
    /// Normal bank account.
    /// - Transfer fee: 0.05%
    /// - Min balance after transaction: >= 50,000 VND
    /// - Max withdraw/transaction: 50,000,000 VND
    /// - Max deposit/transaction: 200,000,000 VND
    /// - Max transfer/day: 100,000,000 VND
    /// - Max transactions/day: 20
    /// - No overdraft
    /// </summary>
    public class NormalAccount : BankAccount
    {
        private const double TRANSFER_FEE = 0.0005;          // 0.05%
        private const double MIN_BAL = 50000;                 // 50,000 VND
        private const double MAX_WITHDRAW = 50000000;         // 50,000,000 VND
        private const double MAX_DEPOSIT = 200000000;         // 200,000,000 VND
        private const double MAX_TRANSFER_DAY = 100000000;    // 100,000,000 VND/day
        private const int MAX_TXN_DAY = 20;

        // Override abstract properties
        public override AccountType Type => AccountType.Normal;
        public override double TransferFeeRate => TRANSFER_FEE;
        public override double MinimumBalance => MIN_BAL;
        public override double MaxWithdrawPerTransaction => MAX_WITHDRAW;
        public override double MaxTransferPerDay => MAX_TRANSFER_DAY;
        public override int MaxTransactionsPerDay => MAX_TXN_DAY;
        public override double MaxDepositPerTransaction => MAX_DEPOSIT;

        // Constructor
        public NormalAccount(string accountNumber, string ownerName, double initialBalance)
            : base(accountNumber, ownerName, initialBalance) { }

        /// <summary>
        /// Withdraw from Normal Account.
        /// - Cannot exceed max withdraw (50M)
        /// - Balance after must >= 50,000 VND
        /// </summary>
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than 0.");

            if (amount > MAX_WITHDRAW)
                throw new ArgumentException($"Max withdrawal per transaction: {MAX_WITHDRAW:N0} VND.");

            CheckDailyTransactionLimit();

            double balanceAfter = Balance - amount;
            if (balanceAfter < MIN_BAL)
                throw new InvalidOperationException(
                    $"Insufficient balance. Must keep minimum {MIN_BAL:N0} VND. " +
                    $"Max withdrawable: {(Balance - MIN_BAL):N0} VND.");

            Balance -= amount;
            IncrementDailyTransaction();
            RecordTransaction(TransactionType.Withdraw, amount, "Withdrawal");
            Console.WriteLine($"  >> Withdrawal successful! New balance: {Balance:N0} VND");
        }

        /// <summary>
        /// Transfer from Normal Account.
        /// - Fee: 0.05% of transfer amount
        /// - Total deduction = amount + fee
        /// - Balance after must >= 50,000 VND
        /// </summary>
        public override void Transfer(BankAccount toAccount, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than 0.");

            CheckDailyTransactionLimit();
            CheckDailyTransferLimit(amount);

            double fee = amount * TRANSFER_FEE;
            double totalDeduction = amount + fee;
            double balanceAfter = Balance - totalDeduction;

            if (balanceAfter < MIN_BAL)
                throw new InvalidOperationException(
                    $"Insufficient balance. Transfer: {amount:N0} + Fee: {fee:N0} = {totalDeduction:N0} VND. " +
                    $"Must keep minimum {MIN_BAL:N0} VND.");

            Balance -= totalDeduction;
            IncrementDailyTransaction();
            AddToDailyTransferTotal(amount);
            RecordTransaction(TransactionType.TransferOut, totalDeduction,
                $"Transfer to {toAccount.AccountNumber} | Amount: {amount:N0} | Fee: {fee:N0}");

            // Credit the receiver
            toAccount.Deposit(amount);

            Console.WriteLine($"  >> Transfer successful! Fee: {fee:N0} VND. New balance: {Balance:N0} VND");
        }
    }
}
