using Calass_work.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Model
{
    internal class Cinema : BaseEntity
    {
        public string Name { get; set; }
        public string City { get; set; }
        public int TicketCapacity { get; set; }
        public int TicketsSold { get; set; }
    }
}
