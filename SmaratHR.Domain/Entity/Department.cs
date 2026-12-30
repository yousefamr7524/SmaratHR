using SmaratHR.Domain.Common;
using SmaratHR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmaratHR.Domain.Entity
{
    public class Department:BaseEntity
    { 
        public String Name { get; set; }
        public String? Description { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Employee> employees { get; set; }
        public ICollection<Position> Positions { get; set; }
    = new List<Position>();
    }
}
