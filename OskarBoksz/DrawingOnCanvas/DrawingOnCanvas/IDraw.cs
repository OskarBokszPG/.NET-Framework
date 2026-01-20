using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace DrawingOnCanvas
{
    internal interface IDraw
    {
        void SetLocation (int x, int y);
        void Draw(Canvas canvas);
    }
}
