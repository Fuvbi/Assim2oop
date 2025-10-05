using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assim2
{
    internal struct Rectangle
    {
        #region Attributes 
       private double width;
       private double height;
        #endregion


        #region Constructors 
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }
        #endregion


        #region Getter Setter
        public double Width { 
            get { return width; }

            set
            {
                if(value < 0)
                {
                    Console.WriteLine("Error: Width cannot be negative.");

                }
                width = value;
            }
        }

        public double Height
        {
            get { return height; }

            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Height cannot be negative. Value not set.");

                }
                height = value;
            }
        }

        #endregion



        #region Methods

        public double Area()
        {
            return height* width;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
        }
        #endregion

    }
}
