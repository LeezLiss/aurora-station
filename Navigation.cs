using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuroraStation
{
    public static class Navigation
    {
        public static int GetX()
        {
            return 1200;
        }
        public static int GetY()
        {
            return -800;
        }
        public static double DistanceToBase(int baseX, int baseY)
        {
            int dx = GetX() - baseX;
            int dy = GetY() - baseY;
            return Math.Sqrt(dx * dx + dy * dy);
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Навигация:");
            Console.WriteLine("  Координаты: (" + GetX() + "; " + GetY() + ")");
            Console.WriteLine("  Расстояние до базы: " + DistanceToBase(0, 0).ToString("F1"));
        }
    }
}
