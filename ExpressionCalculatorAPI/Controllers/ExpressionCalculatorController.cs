using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExpressionCalculatorAPI.Models;
using ExpressionCalculatorAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpressionCalculatorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpressionCalculatorController : ControllerBase
    {
        private readonly IExpressionCalculatorService _calculatorService;

        public ExpressionCalculatorController(IExpressionCalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        /// <summary>
        /// Evaluates a mathematical expression and returns the result
        /// </summary>
        /// <param name="request">The expression to evaluate</param>
        /// <returns>The result of the expression</returns>
        [HttpPost("evaluate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ExpressionResult>> EvaluateExpression([FromBody] ExpressionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Expression))
            {
                return BadRequest("Invalid Input data");
            }

            try
            {
                var record = await _calculatorService.EvaluateExpressionAsync(request.Expression);
                
                return Ok(new ExpressionResult
                {
                    Expression = record.Expression,
                    Result = record.Result
                });
            }
            catch (ArgumentException)
            {
                return BadRequest("Invalid Input data");
            }
            catch (Exception ex)
            {
                // For other unexpected exceptions, log them but still return a consistent message
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return BadRequest("Invalid Input data");
            }
        }

        /// <summary>
        /// Finds expressions by their result
        /// </summary>
        /// <param name="result">The result to search for</param>
        /// <returns>A list of expressions with the specified result</returns>
        [HttpGet("find/{result}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExpressionRecord>>> FindExpressionsByResult(double result)
        {
            var records = await _calculatorService.FindExpressionsByResultAsync(result);
            return Ok(records);
        }
    }

    public class ExpressionRequest
    {
        public string Expression { get; set; } = string.Empty;
    }

    public class ExpressionResult
    {
        public string Expression { get; set; } = string.Empty;
        public double Result { get; set; }
    }
}
