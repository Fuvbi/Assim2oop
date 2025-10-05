using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assim2
{
    internal struct Person2
    {
        #region Attributes 
        private string name;
        private int age;
        #endregion

        #region Constructors
        public Person2(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
        #endregion

        public string Name
        {
            get { return name; }
            set
            {
                if (name is not null )
                {
                    name = value;
                }
                else
                {
                    name = "Unknown"; 
                }
            }
        }

        public int Age
        {
            get { 
                 return age;
            }
            set
            {
                if (value >= 0)
                {
                    age = value;
                }
                else
                {
                    age = 0; 
                }
            }
        }



    }
}
