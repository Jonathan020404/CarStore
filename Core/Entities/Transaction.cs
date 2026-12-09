using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Transaction
    {
        public required DateTime Date { get; set; }
        public required TransactionType TransactionsType { get; set; }
        public double Price { get; set; }
        public int CustomerId { get; set; }
        public int CarTypeId { get; set; }
        public required Customer Customer { get; set; }
        public required Car Car { get; set; }
    }
}