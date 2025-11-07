using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public class Platform
    {
        public int PlatformID { get; set; }
        public string PlatformName { get; set; } = null!;

        public List<GameStock>? GameStocks { get; set; } = new List<GameStock>();
    }
}
