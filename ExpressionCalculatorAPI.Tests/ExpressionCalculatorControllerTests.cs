using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExpressionCalculatorAPI.Controllers;
using ExpressionCalculatorAPI.Models;
using ExpressionCalculatorAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ExpressionCalculatorAPI.Tests
{
    public class ExpressionCalculatorControllerTests
    {
        [Theory]
        [InlineData("2+2", 4)]
        [InlineData("3*4", 12)]
        [InlineData("10-5", 5)]
        public async Task EvaluateExpression_ValidExpression_ReturnsOkResult(string expression, double expectedResult)
        {
            // Arrange
            var mockService = new Mock<IExpressionCalculatorService>();
            mockService.Setup(s => s.EvaluateExpressionAsync(expression))
                .ReturnsAsync(new ExpressionRecord
                {
                    Expression = expression,
                    Result = expectedResult,
                    Timestamp = DateTime.UtcNow
                });
                
            var controller = new ExpressionCalculatorController(mockService.Object);
            var request = new ExpressionRequest { Expression = expression };
            
            // Act
            var actionResult = await controller.EvaluateExpression(request);
            
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<ExpressionResult>(okResult.Value);
            Assert.Equal(expression, returnValue.Expression);
            Assert.Equal(expectedResult, returnValue.Result);
        }
        
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task EvaluateExpression_InvalidRequest_ReturnsBadRequest(string expression)
        {
            // Arrange
            var mockService = new Mock<IExpressionCalculatorService>();
            var controller = new ExpressionCalculatorController(mockService.Object);
            
            ExpressionRequest request = expression == null ? null : new ExpressionRequest { Expression = expression };
            
            // Act
            var actionResult = await controller.EvaluateExpression(request);
            
            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            Assert.Equal("Invalid Input data", badRequestResult.Value);
        }
        
        [Theory]
        [InlineData("3/0")]
        [InlineData("2+a")]
        [InlineData("invalid")]
        public async Task EvaluateExpression_ServiceThrowsArgumentException_ReturnsBadRequest(string expression)
        {
            // Arrange
            var mockService = new Mock<IExpressionCalculatorService>();
            mockService.Setup(s => s.EvaluateExpressionAsync(expression))
                .ThrowsAsync(new ArgumentException("Invalid Input data"));
                
            var controller = new ExpressionCalculatorController(mockService.Object);
            var request = new ExpressionRequest { Expression = expression };
            
            // Act
            var actionResult = await controller.EvaluateExpression(request);
            
            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            Assert.Equal("Invalid Input data", badRequestResult.Value);
        }
        
        [Fact]
        public async Task FindExpressionsByResult_ReturnsOkResult()
        {
            // Arrange
            var mockService = new Mock<IExpressionCalculatorService>();
            var records = new List<ExpressionRecord>
            {
                new ExpressionRecord { Expression = "2+2", Result = 4, Timestamp = DateTime.UtcNow },
                new ExpressionRecord { Expression = "3+1", Result = 4, Timestamp = DateTime.UtcNow }
            };
            
            mockService.Setup(s => s.FindExpressionsByResultAsync(4))
                .ReturnsAsync(records);
                
            var controller = new ExpressionCalculatorController(mockService.Object);
            
            // Act
            var actionResult = await controller.FindExpressionsByResult(4);
            
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<ExpressionRecord>>(okResult.Value);
            Assert.Equal(2, ((List<ExpressionRecord>)returnValue).Count);
        }
    }
}
