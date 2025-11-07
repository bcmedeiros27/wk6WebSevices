using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public class Title
    {
        public int TitleID { get; set; }
        public string TitleName { get; set; } = null!;

        public List<GameStock>? GameStocks { get; set; } = new List<GameStock>();
    }
}
