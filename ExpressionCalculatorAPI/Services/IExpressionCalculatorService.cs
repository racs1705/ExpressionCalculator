using System.Collections.Generic;
using System.Threading.Tasks;
using ExpressionCalculatorAPI.Models;

namespace ExpressionCalculatorAPI.Services
{
    public interface IExpressionCalculatorService
    {
        /// <summary>
        /// Evaluates a mathematical expression and stores the result in the database
        /// </summary>
        /// <param name="expression">The mathematical expression to evaluate</param>
        /// <returns>The expression record with the result</returns>
        Task<ExpressionRecord> EvaluateExpressionAsync(string expression);

        /// <summary>
        /// Finds all expressions that resulted in the specified value
        /// </summary>
        /// <param name="result">The result to search for</param>
        /// <returns>A list of expression records with the specified result</returns>
        Task<IEnumerable<ExpressionRecord>> FindExpressionsByResultAsync(double result);
    }
}
