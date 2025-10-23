using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny._15._project
{
    class Program
    {
        static async Task Main()
        {
         
            Arena arena = new Arena();
            arena.AddUnit(new Warrior("Боромир"));
            arena.AddUnit(new Mage("Гендальф"));
            arena.AddUnit(new Archer("Леголас"));
            arena.StartBattle();
        }
    }
}
