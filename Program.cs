using ManagerBank.Enums;
using ManagerBank.Models;
using ManagerBank.Services;

namespace ManagerBank
{
    /// <summary>
    /// Main program class - Console Application entry point.
    /// Displays menu and handles user input with full error handling.
    /// </summary>
    internal class Program
    {
        private static BankService _bankService = new BankService();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                DisplayMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        DepositMoney();
                        break;
                    case "3":
                        WithdrawMoney();
                        break;
                    case "4":
                        TransferMoney();
                        break;
                    case "5":
                        ShowAccount();
                        break;
                    case "6":
                        ShowAllAccounts();
                        break;
                    case "7":
                        ShowTransactionHistory();
                        break;
                    case "8":
                        ApplyMonthlyInterest();
                        break;
                    case "9":
                        ApplyOverdraftFees();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\n  Goodbye! Thank you for using Bank Management System.");
                        break;
                    default:
                        Console.WriteLine("\n  Invalid choice. Please try again.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        /// <summary>
        /// Displays the main menu.
        /// </summary>
        static void DisplayMenu()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         BANK MANAGEMENT SYSTEM             ");
            Console.WriteLine("============================================");
            Console.WriteLine("  1. Create Account");
            Console.WriteLine("  2. Deposit");
            Console.WriteLine("  3. Withdraw");
            Console.WriteLine("  4. Transfer");
            Console.WriteLine("  5. Show Account Info");
            Console.WriteLine("  6. Show All Accounts");
            Console.WriteLine("  7. Transaction History");
            Console.WriteLine("  8. Apply Monthly Interest (VIP)");
            Console.WriteLine("  9. Apply Overdraft Fees (Special)");
            Console.WriteLine("  0. Exit");
            Console.WriteLine("============================================");
            Console.Write("  Enter your choice: ");
        }

        /// <summary>
        /// Creates a new bank account with user input.
        /// </summary>
        static void CreateAccount()
        {
            try
            {
                Console.WriteLine("\n--- Create New Account ---");

                Console.Write("  Account Number: ");
                string? accNumber = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(accNumber))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                Console.Write("  Owner Name: ");
                string? ownerName = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(ownerName))
                {
                    Console.WriteLine("  Error: Owner name cannot be empty.");
                    return;
                }

                Console.Write("  Initial Balance: ");
                if (!double.TryParse(Console.ReadLine(), out double balance) || balance < 0)
                {
                    Console.WriteLine("  Error: Invalid balance. Must be a non-negative number.");
                    return;
                }

                Console.WriteLine("  Account Type:");
                Console.WriteLine("    1. Normal");
                Console.WriteLine("    2. VIP");
                Console.WriteLine("    3. Special");
                Console.Write("  Choose type (1-3): ");
                string? typeChoice = Console.ReadLine()?.Trim();

                AccountType type = typeChoice switch
                {
                    "1" => AccountType.Normal,
                    "2" => AccountType.VIP,
                    "3" => AccountType.Special,
                    _ => throw new ArgumentException("Invalid account type selection.")
                };

                var account = _bankService.CreateAccount(accNumber, ownerName, balance, type);
                Console.WriteLine($"\n  >> Account created successfully!");
                account.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Deposits money into an account.
        /// </summary>
        static void DepositMoney()
        {
            try
            {
                Console.WriteLine("\n--- Deposit Money ---");

                Console.Write("  Account Number: ");
                string? accNumber = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(accNumber))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                var account = _bankService.GetAccount(accNumber);
                Console.WriteLine($"  Account: {account.OwnerName} ({account.Type})");
                Console.WriteLine($"  Current Balance: {account.Balance:N0} VND");

                Console.Write("  Amount to deposit: ");
                if (!double.TryParse(Console.ReadLine(), out double amount))
                {
                    Console.WriteLine("  Error: Invalid amount.");
                    return;
                }

                account.Deposit(amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Withdraws money from an account.
        /// Uses polymorphism - each account type has its own rules.
        /// </summary>
        static void WithdrawMoney()
        {
            try
            {
                Console.WriteLine("\n--- Withdraw Money ---");

                Console.Write("  Account Number: ");
                string? accNumber = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(accNumber))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                var account = _bankService.GetAccount(accNumber);
                Console.WriteLine($"  Account: {account.OwnerName} ({account.Type})");
                Console.WriteLine($"  Current Balance: {account.Balance:N0} VND");

                // Show available amount for Special accounts
                if (account is SpecialAccount special)
                {
                    Console.WriteLine($"  Available (incl. overdraft): {special.AvailableAmount:N0} VND");
                }

                Console.Write("  Amount to withdraw: ");
                if (!double.TryParse(Console.ReadLine(), out double amount))
                {
                    Console.WriteLine("  Error: Invalid amount.");
                    return;
                }

                // Polymorphism - calls the correct override based on account type
                account.Withdraw(amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Transfers money between two accounts.
        /// Uses polymorphism for fee calculation and validation.
        /// </summary>
        static void TransferMoney()
        {
            try
            {
                Console.WriteLine("\n--- Transfer Money ---");

                Console.Write("  From Account Number: ");
                string? fromAcc = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(fromAcc))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                var fromAccount = _bankService.GetAccount(fromAcc);
                Console.WriteLine($"  Sender: {fromAccount.OwnerName} ({fromAccount.Type}) - Balance: {fromAccount.Balance:N0} VND");

                Console.Write("  To Account Number: ");
                string? toAcc = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(toAcc))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                if (fromAcc == toAcc)
                {
                    Console.WriteLine("  Error: Cannot transfer to the same account.");
                    return;
                }

                var toAccount = _bankService.GetAccount(toAcc);
                Console.WriteLine($"  Receiver: {toAccount.OwnerName} ({toAccount.Type})");

                Console.Write("  Amount to transfer: ");
                if (!double.TryParse(Console.ReadLine(), out double amount))
                {
                    Console.WriteLine("  Error: Invalid amount.");
                    return;
                }

                // Show fee info
                if (fromAccount.TransferFeeRate > 0)
                {
                    double fee = amount * fromAccount.TransferFeeRate;
                    Console.WriteLine($"  Transfer fee ({fromAccount.TransferFeeRate * 100}%): {fee:N0} VND");
                    Console.WriteLine($"  Total deduction: {(amount + fee):N0} VND");
                }
                else
                {
                    Console.WriteLine("  Transfer fee: FREE");
                }

                Console.Write("  Confirm transfer? (Y/N): ");
                string? confirm = Console.ReadLine()?.Trim().ToUpper();
                if (confirm != "Y")
                {
                    Console.WriteLine("  Transfer cancelled.");
                    return;
                }

                // Polymorphism - calls the correct override based on account type
                fromAccount.Transfer(toAccount, amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows detailed information for a specific account.
        /// </summary>
        static void ShowAccount()
        {
            try
            {
                Console.WriteLine("\n--- Show Account Info ---");

                Console.Write("  Account Number: ");
                string? accNumber = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(accNumber))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                var account = _bankService.GetAccount(accNumber);
                Console.WriteLine();
                // Polymorphism - calls the correct DisplayInfo override
                account.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows all accounts in the system.
        /// </summary>
        static void ShowAllAccounts()
        {
            Console.WriteLine("\n--- All Accounts ---\n");
            _bankService.DisplayAllAccounts();
        }

        /// <summary>
        /// Shows transaction history for a specific account.
        /// </summary>
        static void ShowTransactionHistory()
        {
            try
            {
                Console.WriteLine("\n--- Transaction History ---");

                Console.Write("  Account Number: ");
                string? accNumber = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(accNumber))
                {
                    Console.WriteLine("  Error: Account number cannot be empty.");
                    return;
                }

                var account = _bankService.GetAccount(accNumber);
                account.DisplayTransactionHistory();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Applies monthly interest to all VIP accounts.
        /// </summary>
        static void ApplyMonthlyInterest()
        {
            Console.WriteLine("\n--- Apply Monthly Interest (VIP Accounts) ---\n");
            _bankService.ApplyMonthlyInterestAll();
        }

        /// <summary>
        /// Applies overdraft fees to all Special accounts.
        /// </summary>
        static void ApplyOverdraftFees()
        {
            Console.WriteLine("\n--- Apply Overdraft Fees (Special Accounts) ---\n");
            _bankService.ApplyOverdraftFeesAll();
        }
    }
}
