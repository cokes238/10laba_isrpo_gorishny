using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny._15._project
{
    public class Arena
    {
        private List<IUnit> _units = new List<IUnit>();

        public void AddUnit(IUnit unit)
        {
            _units.Add(unit);
        }

        public void StartBattle()
        {
            Console.WriteLine("Битва началась!");
            foreach (var attacker in _units)
            {
                foreach (var defender in _units)
                {
                    if (attacker != defender)
                        attacker.Attack(defender);
                }
            }
        }
    }
}
