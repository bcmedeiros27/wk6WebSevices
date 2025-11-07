using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public class GameStock
    {
        public int GameStockID { get; set; }

        
        public int TitleID { get; set; }
        public int PlatformID { get; set; }

        
        public Title? Title { get; set; } = null!;
        public Platform Platform { get; set; } = null!;

        public List<Rental>? Rentals { get; set; } = new List<Rental>();
    }
}
