using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_5
{
    internal class Point
    {
        public int x = 0;
        public int y = 0;

        public Point(int x, int y) { 
            this.x = x;
            this.y = y;
        }

        public void Deconstruct(out int xVal, out int yVal)
        {
            xVal = this.x;
            yVal = this.y;

        }
    }
}
