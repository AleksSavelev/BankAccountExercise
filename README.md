# BankAccountExercise

A small C# exercise that models a simple bank account and demonstrates unit testing with xUnit.

## Project purpose

This solution contains a minimal `BankAccount` implementation that supports deposits, withdrawals, and transfers between accounts. The project is intended as an exercise in designing simple domain logic, validating input, and writing unit tests.

## What I changed

- Added input validation to `BankAccount.Deposit` (throws `ArgumentException` when amount &le; 0).
- Hardened `BankAccount.Withdraw` to validate positive amounts and preserved the `InsufficientFundsException` for insufficient balance.
- Hardened `BankAccount.Transfer` to validate the `targetAccount` is not null and that the transfer amount is > 0; reuses `Withdraw` to enforce sufficient funds.
- Added XML documentation (`<summary>` and `<param>`) for public properties, constructor, and methods, plus detailed inline comments explaining the logic and rationale.
- Added unit tests (`BankAccountProject.Tests/UnitTest1.cs`) covering `Deposit` behavior:
  - `Deposit_WithPositiveAmount_IncreasesBalance`
  - `Deposit_WithNegativeAmount_ThrowsArgumentException`
  - `Deposit_WithZeroAmount_ThrowsArgumentException`

## Prerequisites

- .NET SDK 6.0 or later installed and available on PATH.
- PowerShell (Windows) or any terminal that can run `dotnet` commands.

## How to build

From the repository root (where `BankAccountExercise.sln` lives), run:

```powershell
# build the solution
dotnet build "$(Resolve-Path .)\BankAccountExercise.sln"
```

Alternatively, build a single project:

```powershell
dotnet build .\BankAccountProject\BankAccountProject.csproj
```

## How to run the console app

If you want to run the sample console app (if present), run:

```powershell
dotnet run --project .\BankAccountProject\BankAccountProject.csproj
```

Note: the sample console app is minimal; the main value in this repo is the `BankAccount` class and tests.

## How to run tests

From the repository root, run tests for the solution:

```powershell
dotnet test "$(Resolve-Path .)\BankAccountExercise.sln"
```

Or run the test project directly:

```powershell
dotnet test .\BankAccountProject.Tests\BankAccountProject.Tests.csproj
```

## Notes / Next steps

- Consider adding tests for `Withdraw` and `Transfer` edge cases (insufficient funds, null target account).
- Optionally make `AccountNumber` immutable if account identifiers should not change after construction.

If you'd like, I can add the additional tests and a small CI workflow to run tests automatically on push.
