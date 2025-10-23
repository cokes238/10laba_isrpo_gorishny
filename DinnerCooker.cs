using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny
{
    public static class DinnerCooker
    {
        public static async Task<string> MakeSoupAsync()
        {
            Console.WriteLine("Начали варить суп...");
            await Task.Delay(3000);
            return "Суп";
        }

        public static async Task<string> MakeSaladAsync()
        {
            Console.WriteLine("Начали резать салат...");
            await Task.Delay(1000);
            return "Салат";
        }

        public static async Task CookDinnerAsync()
        {
            // Запускаем задачи параллельно
            Task<string> soupTask = MakeSoupAsync();
            Task<string> saladTask = MakeSaladAsync();

            // Ожидаем завершения всех задач
            string soup = await soupTask;
            string salad = await saladTask;

            Console.WriteLine($"Готово: {soup} и {salad}");
        }
    }
}
