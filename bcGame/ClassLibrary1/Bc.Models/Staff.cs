using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public class Staff
    {
        public int StaffID { get; set; }
        public string StaffName { get; set; } = null!;

        public List<Rental>? Rentals { get; set; } = new List<Rental>();
    }
}
