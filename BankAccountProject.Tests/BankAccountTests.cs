using System;
using Xunit;
using BankAccountProject;

namespace BankAccountProject.Tests
{
    /// <summary>
    /// Unit tests for the BankAccount class to ensure proper functionality and error handling.
    /// These tests cover deposit, withdrawal, and transfer operations under various scenarios.
    /// </summary>
    public class BankAccountTests
    {
        #region Constructor Tests

        [Fact]
        public void Constructor_WithAccountNumberAndInitialBalance_SetsPropertiesCorrectly()
        {
            // Arrange
            string accountNumber = "ACC123";
            decimal initialBalance = 1000;

            // Act
            var account = new BankAccount(accountNumber, initialBalance);

            // Assert
            Assert.Equal(accountNumber, account.AccountNumber);
            Assert.Equal(initialBalance, account.Balance);
        }

        [Fact]
        public void Constructor_WithAccountNumberOnly_SetsDefaultBalance()
        {
            // Arrange
            string accountNumber = "ACC456";

            // Act
            var account = new BankAccount(accountNumber);

            // Assert
            Assert.Equal(accountNumber, account.AccountNumber);
            Assert.Equal(0, account.Balance);
        }

        #endregion

        #region Deposit Tests

        [Fact]
        public void Deposit_WithPositiveAmount_IncreasesBalance()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100);
            decimal depositAmount = 50;

            // Act
            account.Deposit(depositAmount);

            // Assert
            Assert.Equal(150, account.Balance);
        }

        [Fact]
        public void Deposit_WithZeroAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100);
            decimal depositAmount = 0;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => account.Deposit(depositAmount));
            Assert.Contains("Deposit amount must be greater than zero", exception.Message);
        }

        [Fact]
        public void Deposit_WithNegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100);
            decimal depositAmount = -50;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => account.Deposit(depositAmount));
            Assert.Contains("Deposit amount must be greater than zero", exception.Message);
        }

        [Fact]
        public void Deposit_MultipleDeposits_AccumulatesBalance()
        {
            // Arrange
            var account = new BankAccount("ACC999", 0);

            // Act
            account.Deposit(100);
            account.Deposit(200);
            account.Deposit(50);

            // Assert
            Assert.Equal(350, account.Balance);
        }

        #endregion

        #region Withdraw Tests

        [Fact]
        public void Withdraw_WithSufficientFunds_DecreasesBalance()
        {
            // Arrange
            var account = new BankAccount("ACC111", 200);
            decimal withdrawAmount = 75;

            // Act
            account.Withdraw(withdrawAmount);

            // Assert
            Assert.Equal(125, account.Balance);
        }

        [Fact]
        public void Withdraw_WithInsufficientFunds_ThrowsInsufficientFundsException()
        {
            // Arrange
            var account = new BankAccount("ACC222", 100);
            decimal withdrawAmount = 150;

            // Act & Assert
            var exception = Assert.Throws<InsufficientFundsException>(() => account.Withdraw(withdrawAmount));
            Assert.Contains("Not enough funds to withdraw", exception.Message);
        }

        [Fact]
        public void Withdraw_ExactBalance_ResultsInZeroBalance()
        {
            // Arrange
            var account = new BankAccount("ACC333", 100);
            decimal withdrawAmount = 100;

            // Act
            account.Withdraw(withdrawAmount);

            // Assert
            Assert.Equal(0, account.Balance);
        }

        [Fact]
        public void Withdraw_WithNegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC444", 200);
            decimal withdrawAmount = -50;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => account.Withdraw(withdrawAmount));
            Assert.Contains("Withdrawal amount must be greater than zero", exception.Message);
            
            // Verify balance remains unchanged
            Assert.Equal(200, account.Balance);
        }

        [Fact]
        public void Withdraw_WithZeroAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC555", 200);
            decimal withdrawAmount = 0;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => account.Withdraw(withdrawAmount));
            Assert.Contains("Withdrawal amount must be greater than zero", exception.Message);
            
            // Verify balance remains unchanged
            Assert.Equal(200, account.Balance);
        }

        #endregion

        #region Transfer Tests

        [Fact]
        public void Transfer_WithSufficientFunds_TransfersAmountCorrectly()
        {
            // Arrange
            var sourceAccount = new BankAccount("ACC444", 500);
            var targetAccount = new BankAccount("ACC555", 200);
            decimal transferAmount = 150;

            // Act
            sourceAccount.Transfer(targetAccount, transferAmount);

            // Assert
            Assert.Equal(350, sourceAccount.Balance);
            Assert.Equal(350, targetAccount.Balance);
        }

        [Fact]
        public void Transfer_WithInsufficientFunds_ThrowsInsufficientFundsException()
        {
            // Arrange
            var sourceAccount = new BankAccount("ACC666", 100);
            var targetAccount = new BankAccount("ACC777", 50);
            decimal transferAmount = 150;

            // Act & Assert
            var exception = Assert.Throws<InsufficientFundsException>(() => sourceAccount.Transfer(targetAccount, transferAmount));
            Assert.Contains("Not enough funds to withdraw", exception.Message);
            
            // Verify balances remain unchanged
            Assert.Equal(100, sourceAccount.Balance);
            Assert.Equal(50, targetAccount.Balance);
        }

        [Fact]
        public void Transfer_WithNullTargetAccount_ThrowsArgumentNullException()
        {
            // Arrange
            var sourceAccount = new BankAccount("ACC888", 500);
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            BankAccount targetAccount = null;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            decimal transferAmount = 100;

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() => sourceAccount.Transfer(targetAccount, transferAmount));
            Assert.Contains("Target account cannot be null", exception.Message);
            
            // Verify source balance remains unchanged
            Assert.Equal(500, sourceAccount.Balance);
        }

        [Fact]
        public void Transfer_WithNegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var sourceAccount = new BankAccount("ACC999", 500);
            var targetAccount = new BankAccount("ACC000", 100);
            decimal transferAmount = -50;

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => sourceAccount.Transfer(targetAccount, transferAmount));
            Assert.Contains("Withdrawal amount must be greater than zero", exception.Message);
            
            // Verify balances remain unchanged
            Assert.Equal(500, sourceAccount.Balance);
            Assert.Equal(100, targetAccount.Balance);
        }

        [Fact]
        public void Transfer_ExactBalance_TransfersAllFunds()
        {
            // Arrange
            var sourceAccount = new BankAccount("ACC111", 300);
            var targetAccount = new BankAccount("ACC222", 100);
            decimal transferAmount = 300;

            // Act
            sourceAccount.Transfer(targetAccount, transferAmount);

            // Assert
            Assert.Equal(0, sourceAccount.Balance);
            Assert.Equal(400, targetAccount.Balance);
        }

        #endregion

        #region Integration Tests

        [Fact]
        public void BankAccount_ComplexScenario_HandlesMultipleOperationsCorrectly()
        {
            // Arrange
            var account1 = new BankAccount("MAIN001", 1000);
            var account2 = new BankAccount("SAVINGS001", 500);

            // Act & Assert - Deposit to account1
            account1.Deposit(200);
            Assert.Equal(1200, account1.Balance);

            // Act & Assert - Withdraw from account1
            account1.Withdraw(300);
            Assert.Equal(900, account1.Balance);

            // Act & Assert - Transfer from account1 to account2
            account1.Transfer(account2, 400);
            Assert.Equal(500, account1.Balance);
            Assert.Equal(900, account2.Balance);

            // Act & Assert - Final operations
            account2.Deposit(100);
            account2.Withdraw(250);
            Assert.Equal(500, account1.Balance);
            Assert.Equal(750, account2.Balance);
        }

        #endregion
    }
}
