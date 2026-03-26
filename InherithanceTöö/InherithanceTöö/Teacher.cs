using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InherithanceTöö
{
    public class Teacher : Person
    {

        public override void Human() 
        {
            Console.WriteLine("This is a teacher. HairColor: " + HairColor + ", Age: " + Age + ".");
        }
    }
}
