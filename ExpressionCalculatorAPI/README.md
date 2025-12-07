# Expression Calculator API

A .NET Core Web API for evaluating mathematical expressions and storing calculation history.

## Features

- Evaluate mathematical expressions (addition, subtraction, multiplication, division)
- Store calculation history in a SQL Server database
- Retrieve expressions by result value
- Resilient design that returns results even if database storage fails
- Input validation using regex pattern matching

## API Endpoints

### POST /api/ExpressionCalculator/evaluate

Evaluates a mathematical expression and returns the result.

**Request:**
```json
{
  "expression": "2 + 2 * 3"
}
```

**Success Response (200 OK):**
```json
{
  "expression": "2 + 2 * 3",
  "result": 8
}
```

**Error Response (400 Bad Request):**
```
Invalid Input data
```

### GET /api/ExpressionCalculator/find/{result}

Finds all expressions that resulted in the specified value.

**Success Response (200 OK):**
```json
[
  {
    "id": 1,
    "expression": "2 + 2 * 3",
    "result": 8,
    "timestamp": "2025-12-07T04:00:00Z"
  },
  {
    "id": 2,
    "expression": "4 * 2",
    "result": 8,
    "timestamp": "2025-12-07T03:30:00Z"
  }
]
```

## Error Handling

- If an expression contains invalid characters (anything other than digits, operators, decimal points, parentheses, and spaces), the API returns "Invalid Input data"
- If an expression cannot be evaluated (e.g., division by zero), the API returns "Invalid Input data"
- Division by zero is specifically detected and handled with appropriate error messages
- If the database is unavailable, the API will still return the calculation result but will log the database error

## Technical Details

- Built with ASP.NET Core 6.0
- Uses Entity Framework Core for database operations
- Uses System.Data.DataTable.Compute for expression evaluation
- Validates expressions using regex pattern matching
- Implements resilient design patterns to handle database failures gracefully

## Recent Updates

- Added resilience to database failures - the API now returns expression results even if database storage fails
- Improved input validation using regex pattern matching instead of character removal
- Standardized error messages for invalid input to consistently return "Invalid Input data"
- Added specific handling for division by zero operations
- Added comprehensive unit test coverage for both service and controller

## Testing

The project includes a comprehensive test suite that covers:

- Service functionality:
  - Successful expression evaluation
  - Complex expression handling
  - Database failure resilience
  - Invalid input handling
  - Division by zero handling
  - Result search functionality

- Controller functionality:
  - Valid expression handling
  - Invalid input handling
  - Error response consistency

To run the tests:

```
dotnet test ExpressionCalculatorAPI.Tests/ExpressionCalculatorAPI.Tests.csproj
```
