using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bc.Models
{
    public interface IDatabaseModel
    {
        int GetPrimaryKey();
        void SetPrimaryKey(int newKey);
    }
}
