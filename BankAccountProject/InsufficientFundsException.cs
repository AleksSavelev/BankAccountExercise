using System;

namespace BankAccountProject
{
    /// <summary>
    /// Exception that is thrown when a bank account operation cannot be completed due to insufficient funds.
    /// This custom exception provides specific handling for financial operations that exceed available balance.
    /// </summary>
    public class InsufficientFundsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the InsufficientFundsException class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        public InsufficientFundsException(string message) : base(message)
        {
        }
    }
}
