using System;

namespace BankAccountProject
{
    /*

    */
    /// <summary>
    /// Represents a simple bank account with an account number and balance, and supports
    /// deposit, withdraw and transfer operations.
    /// </summary>
    public class BankAccount
    {
        /// <summary>
        /// Gets or sets the account number which identifies this bank account.
        /// Setting is public to allow updating the identifier if needed by higher-level logic.
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Gets the current balance of the account. The balance can only be modified by methods
        /// on this class to preserve invariants (for example, preventing external code from
        /// arbitrarily changing the balance).
        /// </summary>
        public decimal Balance { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BankAccount"/> class.
        /// </summary>
        /// <param name="accountNumber">The account number to assign to this account.</param>
        /// <param name="initialBalance">An optional initial balance (defaults to 0).</param>
        public BankAccount(string accountNumber, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        /// <summary>
        /// Deposits the specified <paramref name="amount"/> into the account.
        /// </summary>
        /// <param name="amount">The amount to deposit. Must be greater than zero.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="amount"/> is less than or equal to zero.</exception>
        public void Deposit(decimal amount)
        {
            // Validate input: deposits must be positive values. We disallow zero or negative deposits
            // because they don't make sense for this operation and could hide bugs in callers.
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.", nameof(amount));
            }

            // Add the validated amount to the balance.
            Balance += amount;
        }

        /// <summary>
        /// Withdraws the specified <paramref name="amount"/> from the account if sufficient funds are available.
        /// </summary>
        /// <param name="amount">The amount to withdraw. Must be greater than zero and less than or equal to the current balance.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="amount"/> is less than or equal to zero.</exception>
        /// <exception cref="InsufficientFundsException">Thrown when there are not enough funds to complete the withdrawal.</exception>
        public void Withdraw(decimal amount)
        {
            // Validate input: withdrawal amount must be positive.
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(amount));
            }

            // Business rule: cannot withdraw more than the current balance. Throw a domain-specific
            // exception so callers can distinguish this failure mode from other argument/IO errors.
            if (amount > Balance)
            {
                throw new InsufficientFundsException("Not enough funds to withdraw.");
            }

            // Subtract the amount after all validations pass.
            Balance -= amount;
        }

        /// <summary>
        /// Transfers the specified <paramref name="amount"/> from this account to <paramref name="targetAccount"/>.
        /// The operation withdraws from the source account first and then deposits into the target account.
        /// </summary>
        /// <param name="targetAccount">The account that will receive the funds. Cannot be null.</param>
        /// <param name="amount">The amount to transfer. Must be greater than zero and not exceed the current balance.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="targetAccount"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="amount"/> is less than or equal to zero.</exception>
        /// <exception cref="InsufficientFundsException">Thrown when there are not enough funds to complete the transfer.</exception>
        public void Transfer(BankAccount targetAccount, decimal amount)
        {
            // Defensive programming: ensure a valid target account is provided before performing
            // any mutating operations. This prevents a situation where funds are withdrawn
            // from this account and then the subsequent deposit fails due to a null target,
            // leaving money removed from the source with no recipient.
            if (targetAccount == null)
            {
                throw new ArgumentNullException(nameof(targetAccount), "Target account must not be null.");
            }

            // Validate amount early to avoid performing unnecessary state changes.
            if (amount <= 0)
            {
                throw new ArgumentException("Transfer amount must be greater than zero.", nameof(amount));
            }

            // Reuse Withdraw to enforce sufficient-funds logic and keep behaviour consistent.
            Withdraw(amount);

            // Deposit into the target account. Deposit already validates the amount, so this
            // call should succeed unless the target account has custom constraints.
            targetAccount.Deposit(amount);
        }
    }
}
