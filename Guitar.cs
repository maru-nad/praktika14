using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class Guitar:Instrument
    {
        public override void Play()
        {
            Console.WriteLine("Брень-брень!");
        }
    }
}
