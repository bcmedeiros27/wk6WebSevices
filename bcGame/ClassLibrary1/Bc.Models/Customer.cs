using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public class Customer : IDatabaseModel
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        public List<Rental> Rentals { get; set; } = new List<Rental>();

        public int GetPrimaryKey() => CustomerID;
        public void SetPrimaryKey(int newKey) => CustomerID = newKey;
    }
}
