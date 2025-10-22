using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp28
{
    internal class Program
    {
        static void Main()
        {
            Cat cat1 = new Cat("Мурзик", 9);
            Cat cat2 = new Cat("Барсик", 9);

            cat1.Speak();
            cat1.Meow();
            cat1.Meow();


            cat2.Speak();
            cat2.Meow();
            cat2.Meow();

            Console.ReadLine();
        }
    }
}
