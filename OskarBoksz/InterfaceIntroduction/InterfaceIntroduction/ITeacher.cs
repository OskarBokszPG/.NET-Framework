using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceIntroduction
{
    internal interface ITeacher: IPerson, IAddress
    {
        string Faculty { get; set; }
    }
}
