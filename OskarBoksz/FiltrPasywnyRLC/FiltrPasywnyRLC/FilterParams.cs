using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FiltrPasywnyRLC
{
    internal class FilterParams
    {
        public double R {  get; set; }
        public double L { get; set; }
        public double C { get; set; }
        public double Uin { get; set; }
        public double Fmin { get; set; }
        public double Fmax { get; set; }
        public int Size { get; set; }
    }
}
