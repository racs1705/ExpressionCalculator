# Expression Calculator Solution

This solution contains the following projects:

1. **ExpressionCalculatorAPI** - A web API for calculating mathematical expressions
2. **ExpressionCalculatorAPI.Tests** - Unit tests for the API project

## Solution Structure

```
ExpressionCalculator/
├── ExpressionCalculatorAPI/         # API project
│   ├── Controllers/                 # API controllers
│   ├── Services/                    # Business logic services
│   ├── Models/                      # Data models
│   ├── Data/                        # Data access layer
│   └── Properties/                  # Project properties
└── ExpressionCalculatorAPI.Tests/   # Test project
    ├── ExpressionCalculatorControllerTests.cs
    └── ExpressionCalculatorServiceTests.cs
```

## Getting Started

To build the solution:

```
cd ExpressionCalculator
dotnet build
```

To run the API:

```
cd ExpressionCalculator/ExpressionCalculatorAPI
dotnet run
```

To run the tests:

```
cd ExpressionCalculator
dotnet test
```
