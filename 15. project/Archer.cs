using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny._15._project
{
    public class Archer : IUnit
    {
        public string Name { get; private set; }
        public int Health { get; private set; }

        public Archer(string name)
        {
            Name = name;
            Health = 130;
        }

        public void Attack(IUnit target)
        {
            Console.WriteLine($"{Name} стреляет из лука в {target.Name}!");
        }
    }
}
