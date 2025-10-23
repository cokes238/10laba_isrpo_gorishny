using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny._15._project
{
    public class Mage : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }

        public Mage(string name)
        {
            Name = name;
            Health = 100;
        }

        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} колдует на {target.Name}!");
        }
    }
}
