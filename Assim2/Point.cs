using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assim2
{
    internal struct Point
    {
        private double X { get; }
        private double Y { get; }


        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double CalculateDistanceTo (Point p) { 
        
            double deltax = X - p.X;
            double deltay = Y - p.Y;
        
           return Math.Sqrt((deltax * deltax) + (deltay * deltay));

        
        }






    }
}
