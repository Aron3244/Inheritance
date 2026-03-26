using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ClassTypes
{
    public class Enemy : GameObject
    {
        public void Attack()
        {
            Console.WriteLine(Name + " attacks ");
        }
    }
}
