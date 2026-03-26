using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ClassTypes
{
    public class Player : GameObject
    {
        public void Move()
        {
            Console.WriteLine(Name + " is moving");
        }
    }
}
