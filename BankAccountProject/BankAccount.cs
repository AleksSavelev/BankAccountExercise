using System;

namespace BankAccountProject
{
    /// <summary>
    /// Represents a bank account with basic operations for deposits, withdrawals, and transfers.
    /// This class provides secure account management with proper validation and exception handling.
    /// </summary>
    public class BankAccount
    {
        /// <summary>
        /// Gets or sets the unique account number for this bank account.
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Gets the current balance of the bank account.
        /// The balance can only be modified through deposit, withdrawal, and transfer operations.
        /// </summary>
        public decimal Balance { get; private set; }

        /// <summary>
        /// Initializes a new instance of the BankAccount class with the specified account number and initial balance.
        /// </summary>
        /// <param name="accountNumber">The unique identifier for the account</param>
        /// <param name="initialBalance">The starting balance for the account (default is 0)</param>
        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        /// <summary>
        /// Deposits the specified amount into the bank account.
        /// The deposit amount must be greater than zero to ensure valid transactions.
        /// </summary>
        /// <param name="amount">The amount to deposit (must be positive)</param>
        /// <exception cref="ArgumentException">Thrown when the deposit amount is zero or negative</exception>
        public void Deposit(decimal amount)
        {
            // Validate that the deposit amount is positive to prevent invalid transactions
            // This ensures data integrity and prevents accidental negative deposits
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.", nameof(amount));
            }
            
            // Add the validated amount to the current balance
            Balance += amount;
        }

        /// <summary>
        /// Withdraws the specified amount from the bank account.
        /// The withdrawal will only proceed if sufficient funds are available and the amount is positive.
        /// </summary>
        /// <param name="amount">The amount to withdraw (must be positive)</param>
        /// <exception cref="ArgumentException">Thrown when the withdrawal amount is zero or negative</exception>
        /// <exception cref="InsufficientFundsException">Thrown when the withdrawal amount exceeds the current balance</exception>
        public void Withdraw(decimal amount)
        {
            // Validate that the withdrawal amount is positive
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(amount));
            }
            
            // Check if the account has sufficient funds for the withdrawal
            // This prevents overdrafts and maintains account integrity
            if (amount > Balance)
            {
                throw new InsufficientFundsException("Not enough funds to withdraw.");
            }
            
            // Subtract the amount from the current balance
            Balance -= amount;
        }

        /// <summary>
        /// Transfers the specified amount from this account to the target account.
        /// This operation combines a withdrawal from the source account and a deposit to the target account.
        /// </summary>
        /// <param name="targetAccount">The destination account for the transfer (cannot be null)</param>
        /// <param name="amount">The amount to transfer</param>
        /// <exception cref="ArgumentNullException">Thrown when the target account is null</exception>
        /// <exception cref="InsufficientFundsException">Thrown when this account has insufficient funds for the transfer</exception>
        public void Transfer(BankAccount targetAccount, decimal amount)
        {
            // Validate that the target account is not null to prevent null reference exceptions
            // This ensures the transfer operation can be completed successfully
            if (targetAccount == null)
            {
                throw new ArgumentNullException(nameof(targetAccount), "Target account cannot be null.");
            }
            
            // Perform the transfer by withdrawing from this account and depositing to the target
            // The Withdraw method will handle insufficient funds validation
            // The Deposit method will handle positive amount validation
            Withdraw(amount);
            targetAccount.Deposit(amount);
        }
    }
}
