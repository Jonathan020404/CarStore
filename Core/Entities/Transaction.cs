
namespace Core.Entities
{
    public class Transaction
    {
        public int CustomerId { get; set; }
        public int CarId { get; set; }
        public Customer Customer { get; set; } = null!;
        public Car Car { get; set; } = null!;
        public required DateTime Date { get; set; } = DateTime.Now;
        public int TransactionTypeId { get; set; }
        public required TransactionType TransactionType { get; set; }
        public double Price { get; set; }

    }
}