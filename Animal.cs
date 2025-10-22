using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp28
{
    internal class Animal
    {
        private string name;
        private int lives;

        public String Name
        {
            get {  return name; }
            set { name = value; }
        }

        public Animal(string name, int lives) 
        { 
            Name = name;
            this.name = Name;
            this.lives = lives;
        }
        public virtual void Speak()
        {
            Console.WriteLine($"{name} издаёт звук.");
        }
    }
}
