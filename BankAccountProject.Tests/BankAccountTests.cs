using System;
using Xunit;
using BankAccountProject;

namespace BankAccountProject.Tests
{
    public class BankAccountTests
    {
        [Fact]
        public void Deposit_WithPositiveAmount_IncreasesBalance()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100m);
            decimal depositAmount = 50m;

            // Act
            account.Deposit(depositAmount);

            // Assert
            Assert.Equal(150m, account.Balance);
        }

        [Fact]
        public void Deposit_WithNegativeAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100m);
            decimal depositAmount = -50m;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => account.Deposit(depositAmount));
        }

        [Fact]
        public void Deposit_WithZeroAmount_ThrowsArgumentException()
        {
            // Arrange
            var account = new BankAccount("ACC789", 100m);
            decimal depositAmount = 0m;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => account.Deposit(depositAmount));
        }
    }
}
