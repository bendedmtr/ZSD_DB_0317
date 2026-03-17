using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _0317
{
    public class Geckos
    {
        public List<string> geckos { get; set; }

        public override string ToString()
        {
            return string.Join(" | ", geckos);
        }
    }
}
