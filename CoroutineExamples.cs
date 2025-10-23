using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny
{
    public static class CoroutineExamples
    {
       
        public static IEnumerable<string> WaitCoroutine()
        {
            yield return "Ждём... 1 секунда";
            yield return "Ждём... 2 секунды";
        }

        public static void DemonstrateCoroutine()
        {
            Console.WriteLine("Демонстрация корутины:");
            foreach (var step in WaitCoroutine())
            {
                Console.WriteLine(step);
                Thread.Sleep(1000); 
            }
            Console.WriteLine("Готово!");
        }

        public static async Task DemonstrateAsyncVersion()
        {
            Console.WriteLine("Демонстрация асинхронного подхода:");
            Console.WriteLine("Ждём... 2 секунды");
            await Task.Delay(2000);
            Console.WriteLine("Готово!");
        }
    }
}
