using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class PostalCode : BaseEntity
    {
        public required string Code { get; set; }
        public int CityId { get; set; }
        public required City City { get; set; }
        public List<Address> Addresses { get; set; } = [];
    }
}