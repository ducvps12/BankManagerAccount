using ManagerBank.Enums;
using ManagerBank.Interfaces;
using ManagerBank.Models;

namespace ManagerBank.Services
{
    /// <summary>
    /// Service class that manages all bank accounts.
    /// Handles account creation, lookup, and system-wide operations.
    /// </summary>
    public class BankService
    {
        private List<BankAccount> _accounts;

        public BankService()
        {
            _accounts = new List<BankAccount>();
        }

        /// <summary>
        /// Creates a new bank account based on the specified type.
        /// Validates that account number is unique.
        /// </summary>
        public BankAccount CreateAccount(string accountNumber, string ownerName,
                                         double initialBalance, AccountType type)
        {
            // Check unique account number
            if (_accounts.Any(a => a.AccountNumber == accountNumber))
                throw new InvalidOperationException($"Account number '{accountNumber}' already exists.");

            // Create account based on type using polymorphism
            BankAccount account = type switch
            {
                AccountType.Normal => new NormalAccount(accountNumber, ownerName, initialBalance),
                AccountType.VIP => new VipAccount(accountNumber, ownerName, initialBalance),
                AccountType.Special => new SpecialAccount(accountNumber, ownerName, initialBalance),
                _ => throw new ArgumentException("Invalid account type.")
            };

            _accounts.Add(account);
            return account;
        }

        /// <summary>
        /// Finds an account by account number. Returns null if not found.
        /// </summary>
        public BankAccount? FindAccount(string accountNumber)
        {
            return _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
        }

        /// <summary>
        /// Gets an account by number, throws if not found.
        /// </summary>
        public BankAccount GetAccount(string accountNumber)
        {
            var account = FindAccount(accountNumber);
            if (account == null)
                throw new InvalidOperationException($"Account '{accountNumber}' not found.");
            return account;
        }

        /// <summary>
        /// Displays all accounts in the system.
        /// </summary>
        public void DisplayAllAccounts()
        {
            if (_accounts.Count == 0)
            {
                Console.WriteLine("  No accounts in the system.");
                return;
            }

            Console.WriteLine($"  Total accounts: {_accounts.Count}\n");
            foreach (var account in _accounts)
            {
                account.DisplayInfo();
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Applies monthly interest to all VIP accounts.
        /// </summary>
        public void ApplyMonthlyInterestAll()
        {
            var vipAccounts = _accounts.OfType<VipAccount>().ToList();
            if (vipAccounts.Count == 0)
            {
                Console.WriteLine("  No VIP accounts found.");
                return;
            }

            Console.WriteLine($"  Applying monthly interest to {vipAccounts.Count} VIP account(s)...\n");
            foreach (var vip in vipAccounts)
            {
                Console.WriteLine($"  Account {vip.AccountNumber} ({vip.OwnerName}):");
                vip.ApplyMonthlyInterest();
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Applies overdraft fees to all Special accounts with negative balance.
        /// </summary>
        public void ApplyOverdraftFeesAll()
        {
            var specialAccounts = _accounts.OfType<SpecialAccount>().ToList();
            if (specialAccounts.Count == 0)
            {
                Console.WriteLine("  No Special accounts found.");
                return;
            }

            Console.WriteLine($"  Checking {specialAccounts.Count} Special account(s) for overdraft...\n");
            foreach (var special in specialAccounts)
            {
                Console.WriteLine($"  Account {special.AccountNumber} ({special.OwnerName}):");
                special.ApplyOverdraftFee();
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Gets the total number of accounts.
        /// </summary>
        public int AccountCount => _accounts.Count;
    }
}
