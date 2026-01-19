using System.ComponentModel.DataAnnotations.Schema;

namespace DailyExpensetracker.Models
{
    public class Expense
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        // Foreign Keys
        public int CategoryId { get; set; }
        public int UserId { get; set; }

        // Navigation Properties
        public Category Category { get; set; }
        public User User { get; set; }

        public DateTime CreatedAt { get; set; }
    }

}
