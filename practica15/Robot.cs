using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica15
{
    interface IWork
    {
        void Work();
    }
    interface ICharge
    {
        void Charge();
    }
    class Robot : IWork, ICharge
    {
        public string Name { get; set; }
        public int Energy { get; set; }
        public Robot(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }

        public void Work()
        {
            if (Energy - 20 < 0)
            {
                Energy = 0;
            }
            else
            {
                Energy -= 20;
            }
            Console.WriteLine($"{Name} работает, уровень энергии: {Energy}");
        }
        public void Charge()
        {
            if (Energy + 50 > 100)
            {
                Energy = 100;
            }
            else
            {
                Energy += 50;
            }
            Console.WriteLine($"{Name} заряжается, уровень энергии: {Energy}");
        }
    }
}
