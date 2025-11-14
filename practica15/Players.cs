using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica15
{
    interface IAttack
    {
        void Attack();
    }

    interface IHeal
    {
        void Heal();
    }

    class Warrior : IAttack
    {
        public void Attack()
        {
            Console.WriteLine("Воин атакует мечом!");
        }
    }

    class Mage : IAttack, IHeal
    {
        public void Attack()
        {
            Console.WriteLine("Маг пускает огненный шар!");
        }
        public void Heal()
        {
            Console.WriteLine("Маг исцеляет раны!");
        }
    }
}
