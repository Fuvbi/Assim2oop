using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Assim2
{
    
    internal struct Person
    {
        #region Property
        private int Age { get; set; }
        private string? Name { get; set; }
        #endregion
        public Person(int Age, string? Name)
        { 
            this.Age = Age;
            this.Name = Name;
        }

        public override string ToString()
        {
            return $"  Name => {Name} :: Age => {Age}";

        }

       


    }
}
