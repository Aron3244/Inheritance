using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTypes
{
    //Kas see peaks olema internal?
    //Ei
        public class GameObject
        {
            public string Name;

            public void Spawn()
            {
                Console.WriteLine(Name + " spawned ");
            }
        }
}
