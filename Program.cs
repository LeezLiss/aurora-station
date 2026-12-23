using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AuroraStation
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Пульт космической станции «Аврора» ===");
            Console.WriteLine("Сводный отчёт по подсистемам:");
            Console.WriteLine();

            LifeSupport.PrintInfo();
            Console.WriteLine();
            Navigation.PrintInfo();
            Console.WriteLine();
            Cargo.PrintInfo();
            Console.WriteLine();
            Communications.PrintInfo();

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
