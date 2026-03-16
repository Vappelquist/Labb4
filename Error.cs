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
        
        internal static void ShowErrorGradeNotFound()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Något gick fel, kunde inte sätta betyg.");
            Console.ResetColor();
            Console.ReadKey();
        }
        
        internal static void ShowErrorIDK()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Något gick fel.");
            Console.ResetColor();
            Console.ReadKey();
        }
        
    }
}