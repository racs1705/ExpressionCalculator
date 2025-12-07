using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ExpressionCalculatorAPI.Data;
using ExpressionCalculatorAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpressionCalculatorAPI.Services
{
    public class ExpressionCalculatorService : IExpressionCalculatorService
    {
        private readonly ApplicationDbContext _context;

        public ExpressionCalculatorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExpressionRecord> EvaluateExpressionAsync(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new ArgumentException("Invalid Input data");
            }

            try
            {
                // Calculate the result using DataTable.Compute
                var result = EvaluateExpression(expression);

                // Create a new record
                var record = new ExpressionRecord
                {
                    Expression = expression,
                    Result = result,
                    Timestamp = DateTime.UtcNow
                };

                try
                {
                    // Try to save to database
                    _context.ExpressionRecords.Add(record);
                    await _context.SaveChangesAsync(default);
                }
                catch (Exception ex)
                {
                    // If database operation fails, log the error but still return the result
                    Console.WriteLine($"Failed to save expression to database: {ex.Message}");
                }

                return record;
            }
            catch (Exception)
            {
                // If expression evaluation fails, return an error message
                throw new ArgumentException("Invalid Input data");
            }
        }

        public async Task<IEnumerable<ExpressionRecord>> FindExpressionsByResultAsync(double result)
        {
            try
            {
                return await _context.ExpressionRecords
                    .Where(r => r.Result == result)
                    .OrderByDescending(r => r.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // If database operation fails, log the error but still return the result
                Console.WriteLine($"Failed to retrieve value from database: {ex.Message}");
                throw new Exception("Failed to retrieve value from database");
            }

        }

        private double EvaluateExpression(string expression)
        {
            try
            {
                // Validate the expression using regex
                var validatedExpression = SanitizeExpression(expression);
                
                // Check for division by zero patterns
                if (ContainsDivisionByZero(validatedExpression))
                {
                    throw new ArgumentException("Invalid Input data");
                }
                
                // Use DataTable.Compute to evaluate the expression
                var dt = new DataTable();
                var result = dt.Compute(validatedExpression, "");
                
                // Convert the result to double
                double doubleResult = Convert.ToDouble(result);
                
                // Check for infinity or NaN, which can result from division by zero
                if (double.IsInfinity(doubleResult) || double.IsNaN(doubleResult))
                {
                    throw new ArgumentException("Invalid Input data");
                }
                
                return doubleResult;
            }
            catch (DivideByZeroException)
            {
                // Specific handling for division by zero
                throw new ArgumentException("Invalid Input data");
            }
            catch (OverflowException)
            {
                // Handle numeric overflow
                throw new ArgumentException("Invalid Input data");
            }
            catch (Exception)
            {
                // Rethrow as ArgumentException with consistent message
                throw new ArgumentException("Invalid Input data");
            }
        }
        
        private bool ContainsDivisionByZero(string expression)
        {
            // Check for common division by zero patterns
            // This is a simple check and might not catch all cases
            return expression.Contains("/0") || 
                   expression.Contains("/ 0") || 
                   expression.Contains("/(0)") || 
                   expression.Contains("/ (0)");
        }

        private string SanitizeExpression(string expression)
        {
            // Valid characters are: digits, operators (+, -, *, /), decimal points, parentheses, and spaces
            var validExpressionPattern = @"^[\d\+\-\*\/\.\(\)\s]+$";
            
            if (!System.Text.RegularExpressions.Regex.IsMatch(expression, validExpressionPattern))
            {
                throw new ArgumentException("Invalid Input data");
            }
            
            return expression;
        }
    }
}
