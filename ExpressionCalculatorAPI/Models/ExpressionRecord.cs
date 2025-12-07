using System;
using System.ComponentModel.DataAnnotations;

namespace ExpressionCalculatorAPI.Models
{
    public class ExpressionRecord
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Expression { get; set; } = string.Empty;
        
        [Required]
        public double Result { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
