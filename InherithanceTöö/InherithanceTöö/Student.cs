using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace InherithanceTöö
{
    public class Student : Person
    {
        public override void Human()
        {
            Console.WriteLine("This is a student. HairColor: " + HairColor + ", Age: " + Age + ".");
        }
    }
}
