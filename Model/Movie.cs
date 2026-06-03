using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calass_work.Base
{
    internal class Movie : BaseEntity
    {
        public string Name { get; set; }
        public string Genre { get; set; }
        public double Duration { get; set; }
        public double Rating { get; set; }
        public double Price { get; set; }
    }
}
