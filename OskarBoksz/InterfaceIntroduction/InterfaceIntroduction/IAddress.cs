using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceIntroduction
{
    internal interface IAddress
    {
        string Street { get; set; }
        uint ZipCode { get; set; }

        string City();
    }
}
