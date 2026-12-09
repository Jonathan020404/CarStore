using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class TransactionType : BaseEntity
    {
        public required string Name { get; set; }
        public List<Transaction> Transactions { get; set; } = [];
    }
}