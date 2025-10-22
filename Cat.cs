using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp28
{
    internal class Cat : Animal
    {
        private int lives;

        public int Lives
        {
            get => lives;
            set
            {
                if (value < 1 || value > 9)
                    Console.WriteLine("Жизни должны быть от 1 до 9!");
                else
                    lives = value;
            }
        }
        public Cat(string name, int Lives) : base(name, Lives) 
        {
            this.Lives = Lives;
            this.Name = name;
        }

        public void Meow()
        {
            if (lives > 1) lives--;
            Console.WriteLine($"{Name} мяукнул, осталось жизней: {lives}");
        }

    }
}
