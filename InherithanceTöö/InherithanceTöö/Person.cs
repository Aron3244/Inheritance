using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InherithanceTöö
{
       public class Person
    {
        public string HairColor;
        public int Age;

        public virtual void Human() 
        {
            Console.WriteLine("This is a Person");
        }
    }
}