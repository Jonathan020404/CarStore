using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Transaction
    {
        public required DateTime Date {get; set;}
        public required TransactionType TransactionsType {get; set;}
        public Double Price {get; set;}
        public required Customer Customer {get; set;}
        // Public Required Car Car {get; set;} Kommer sen vi avvaktar
    }
}