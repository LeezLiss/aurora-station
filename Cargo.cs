using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuroraStation
{
    public class Cargo
    {
        public static int GetContainerCount()
        {
            return 15;
        }
        public static double GetTotalWeight()
        {
            return 2300.5;
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Грузовой отсек:");
            Console.WriteLine("  Контейнеров: " + GetContainerCount());
            Console.WriteLine("  Общий вес: " + GetTotalWeight() + " кг");
        }
    }
}
