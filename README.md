# Bank Account Exercise

## Project Overview

This project implements a comprehensive bank account management system in C# with robust error handling, validation, and comprehensive unit testing. The system demonstrates object-oriented programming principles, exception handling, and test-driven development practices.

## Features

### Core Functionality
- **Bank Account Creation**: Create accounts with unique account numbers and initial balances
- **Deposit Operations**: Add funds to accounts with validation for positive amounts
- **Withdrawal Operations**: Remove funds with insufficient balance protection and positive amount validation
- **Transfer Operations**: Move funds between accounts with comprehensive error handling
- **Custom Exception Handling**: Specialized `InsufficientFundsException` for financial operations

### Enhanced Validations
- **Positive Amount Validation**: All monetary operations validate for positive amounts
- **Null Reference Protection**: Transfer operations validate target account existence
- **Insufficient Funds Protection**: Withdrawal and transfer operations prevent overdrafts
- **Comprehensive Error Messages**: Clear, descriptive error messages for all validation failures

## Project Structure

```
BankAccountExercise/
├── BankAccountProject/
│   ├── BankAccount.cs              # Main bank account class with full documentation
│   ├── InsufficientFundsException.cs # Custom exception for financial operations
│   ├── Program.cs                  # Demonstration program
│   └── BankAccountProject.csproj   # Project configuration
├── BankAccountProject.Tests/
│   ├── BankAccountTests.cs         # Comprehensive unit tests
│   └── BankAccountProject.Tests.csproj # Test project configuration
├── BankAccountExercise.sln         # Solution file
└── README.md                       # This documentation file
```

## Code Enhancements Made

### 1. BankAccount Class Improvements
- **Added XML Documentation**: Complete documentation for all public properties and methods
- **Enhanced Deposit Method**: Added validation for positive amounts with `ArgumentException`
- **Enhanced Withdraw Method**: Added validation for positive amounts
- **Enhanced Transfer Method**: Added null reference checking for target accounts
- **Comprehensive Inline Comments**: Detailed explanations of logic and error handling

### 2. Exception Handling
- **Custom Exception Documentation**: Added comprehensive XML documentation
- **Improved Error Messages**: Clear, actionable error messages for all scenarios
- **Proper Exception Types**: Using appropriate exception types (`ArgumentException`, `ArgumentNullException`, `InsufficientFundsException`)

### 3. Comprehensive Unit Testing
- **17 Unit Tests**: Covering all scenarios including edge cases
- **Test Categories**: Constructor tests, Deposit tests, Withdraw tests, Transfer tests, Integration tests
- **Error Scenario Testing**: Comprehensive validation of all error conditions
- **Integration Testing**: Complex scenarios with multiple operations

## How to Run the Application

### Prerequisites
- .NET 6.0 or later installed on your system
- Visual Studio Code or Visual Studio (recommended)

### Running the Main Application
1. Navigate to the project root directory
2. Run the following command:
   ```bash
   cd BankAccountProject
   dotnet run
   ```

The application will demonstrate:
- Account creation
- Deposit operations
- Withdrawal with insufficient funds (exception handling)
- Transfer operations
- Final balance display

### Running Unit Tests
1. From the solution root directory, run:
   ```bash
   dotnet test
   ```
   
   Or for more detailed output:
   ```bash
   dotnet test --verbosity normal
   ```

2. To run tests from the test project directory:
   ```bash
   cd BankAccountProject.Tests
   dotnet test
   ```

## Test Coverage

The unit tests cover the following scenarios:

### Constructor Tests
- Account creation with initial balance
- Account creation with default balance

### Deposit Tests
- Valid positive deposits
- Invalid zero amount deposits
- Invalid negative amount deposits
- Multiple consecutive deposits

### Withdrawal Tests
- Valid withdrawals with sufficient funds
- Invalid withdrawals with insufficient funds
- Exact balance withdrawals
- Invalid negative amount withdrawals
- Invalid zero amount withdrawals

### Transfer Tests
- Valid transfers between accounts
- Invalid transfers with insufficient funds
- Invalid transfers with null target accounts
- Invalid transfers with negative amounts
- Exact balance transfers

### Integration Tests
- Complex scenarios with multiple operations
- State consistency across operations

## Key Learning Outcomes

This exercise demonstrates:

1. **Object-Oriented Design**: Proper encapsulation with private setters and public methods
2. **Exception Handling**: Custom exceptions and appropriate exception types
3. **Input Validation**: Comprehensive validation for all user inputs
4. **Test-Driven Development**: Extensive unit testing with xUnit framework
5. **Documentation**: Professional XML documentation and inline comments
6. **Error Recovery**: Proper state management during failed operations

## Technologies Used

- **C# (.NET 6)**: Primary programming language and framework
- **xUnit**: Unit testing framework
- **Visual Studio Code**: Development environment
- **Git**: Version control (recommended for submission)

## Next Steps

To extend this project, consider:

1. **Database Integration**: Persist account data to a database
2. **Transaction History**: Track all account operations
3. **Account Types**: Implement different account types (Savings, Checking, etc.)
4. **Interest Calculation**: Add interest calculation for savings accounts
5. **Web API**: Create RESTful API endpoints for account operations
6. **Security**: Add authentication and authorization
7. **Audit Trail**: Implement comprehensive logging and audit trails

## Author

This project was completed as part of a GitHub Copilot training exercise, demonstrating advanced C# programming concepts, comprehensive testing, and professional documentation practices.
