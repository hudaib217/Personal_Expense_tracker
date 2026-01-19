namespace DailyExpensetracker.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; }

        // Optional but useful
        public int UserId { get; set; }

        // Navigation
        public User User { get; set; }
        public ICollection<Expense> Expenses { get; set; }
    }

}
