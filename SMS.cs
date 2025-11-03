using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp24
{
    internal class SMS:Message
    {
        public override void Send()
        {
            Console.WriteLine("SMS отправлено!");
        }
    }
}
