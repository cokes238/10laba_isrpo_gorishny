using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny._15._project
{
    public interface IUnit
    {
        string Name { get; }
        int Health { get; }
        void Attack(IUnit target);
    }
}
