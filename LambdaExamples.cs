using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10laba_isrpo_gorishny
{
    delegate int MathOperation(int a, int b);

    public static class LambdaExamples
    {
        public static void DemonstrateLambdas()
        {
           
            Func<int, int, int> sum = (a, b) => a + b;
            Console.WriteLine($"Сумма 3 и 7: {sum(3, 7)}"); 

            
            Func<int, string> numberToWord = num =>
            {
                switch (num)
                {
                    case 1: return "один";
                    case 2: return "два";
                    default: return "много";
                }
            };
            Console.WriteLine($"Число 2: {numberToWord(2)}"); 

           
            MathOperation add = (a, b) => a + b;
            Console.WriteLine($"2 + 3 = {add(2, 3)}"); 
        }
    }
}
