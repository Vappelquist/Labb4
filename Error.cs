using System;
using System.Collections.Generic;
using System.Text;

namespace Labb4
{
    internal class Error
    {
        internal static void ShowErrorInput()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Fel input");
            Console.ResetColor();
            Console.ReadKey();
        }
        internal static void ShowErrorInputSearchName()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Namnet eller ID:t kunde inte hittas.");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}