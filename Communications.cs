using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuroraStation
{
    public static class Communications
    {
        public static string FormatSignal(string message)
        {
            return "[AURORA] " + message;
        }
        public static bool IsStable()
        {
            return true;
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Связь:");
            Console.WriteLine("  Сигнал: " + FormatSignal("Связь установлена"));
            Console.WriteLine("  Стабильность: " + (IsStable() ? "стабильна" : "нестабильна"));
        }
    }
}
