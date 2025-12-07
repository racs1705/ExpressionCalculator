using ExpressionCalculatorAPI.Data;
using ExpressionCalculatorAPI.Models;
using ExpressionCalculatorAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpressionCalculatorAPI.Tests
{
    public class ExpressionCalculatorServiceTests
    {
        [Theory]
        [InlineData("2+2", 4)]
        [InlineData("(2+3)*4-1", 19)]
        [InlineData("10/2", 5)]
        [InlineData("2*3+4", 10)]
        public async Task EvaluateExpressionAsync_ValidExpression_ReturnsCorrectResult(string expression, double expectedResult)
        {
            // Arrange
            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
            var service = new ExpressionCalculatorService(mockContext.Object);
            
            // Act
            var result = await service.EvaluateExpressionAsync(expression);
            
            // Assert
            Assert.Equal(expression, result.Expression);
            Assert.Equal(expectedResult, result.Result);
        }
        
        [Fact]
        public async Task EvaluateExpressionAsync_DatabaseFailure_StillReturnsResult()
        {
            // Arrange
            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());            
            var service = new ExpressionCalculatorService(mockContext.Object);
            
            // Act
            var result = await service.EvaluateExpressionAsync("2+2");
            
            // Assert
            Assert.Equal("2+2", result.Expression);
            Assert.Equal(4, result.Result);
        }
        
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [InlineData("2+a")]
        [InlineData("2*$")]
        [InlineData("hello")]
        [InlineData("3/0")]
        [InlineData("5/(2-2)")]
        [InlineData("1+2+3/0")]
        public async Task EvaluateExpressionAsync_InvalidExpression_ThrowsArgumentException(string expression)
        {
            // Arrange
            var mockContext = new Mock<ApplicationDbContext>(new DbContextOptions<ApplicationDbContext>());
            var service = new ExpressionCalculatorService(mockContext.Object);
            
            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.EvaluateExpressionAsync(expression));
            Assert.Equal("Invalid Input data", exception.Message);
        }
        
        [Fact]
        public async Task FindExpressionsByResultAsync_ReturnsMatchingExpressions()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
                
            // Create a context for adding data
            using (var context = new ApplicationDbContext(options))
            {
                context.ExpressionRecords.Add(new ExpressionRecord { Expression = "2+2", Result = 4, Timestamp = DateTime.UtcNow });
                context.ExpressionRecords.Add(new ExpressionRecord { Expression = "3+1", Result = 4, Timestamp = DateTime.UtcNow });
                context.ExpressionRecords.Add(new ExpressionRecord { Expression = "5+5", Result = 10, Timestamp = DateTime.UtcNow });
                await context.SaveChangesAsync();
            }
            
            // Use a separate context for testing to ensure data was saved
            using (var context = new ApplicationDbContext(options))
            {
                var service = new ExpressionCalculatorService(context);
                
                // Act
                var results = await service.FindExpressionsByResultAsync(4);
                
                // Assert
                Assert.Equal(2, results.Count());
                Assert.Contains(results, r => r.Expression == "2+2");
                Assert.Contains(results, r => r.Expression == "3+1");
            }
        }
    }
}
