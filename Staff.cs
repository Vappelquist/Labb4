using System;
using System.Collections.Generic;
using Labb4.Scaffold;

using System.Text;

namespace Labb4
{
    internal class Staff
    {
        internal static void PrintStaff()
        {
            using var context = new SchoolContext();
            foreach (var staff in context.Staff)
            {
                Console.WriteLine($"ID: {staff.Id}, Name: {staff.Firstname} {staff.Lastname}, Title: {staff.Title}");
            }
        }
        internal static void PrintStaffDESC()
        {
            using var context = new SchoolContext();
            foreach (var staff in context.Staff.OrderByDescending(s => s.Firstname))
            {
                Console.WriteLine($"ID: {staff.Id}, Name: {staff.Firstname} {staff.Lastname}, Title: {staff.Title}");
            }
        }
        internal static void PrintStaffSearch()
        {
            bool continuesearch = true;
            while (continuesearch)
            {
                using var context = new SchoolContext();
                Console.WriteLine("Sök efter personal: ");
                string search = Console.ReadLine();
                foreach (var person in context.Staff)
                {
                    if (person.Firstname.Contains(search) || person.Lastname.Contains(search))
                    {
                        Console.WriteLine($"{person.Id} | {person.Firstname} {person.Lastname} ");
                    }

                }
                if (!context.Staff.Any(s => s.Firstname.Contains(search) || s.Lastname.Contains(search)))
                {
                    Console.WriteLine("Vi hittade tyvärr ingen personal med det namnet.");
                }
                Console.WriteLine("Vill du fortsätta?");
                Console.WriteLine("1. Ja");
                if (int.TryParse(Console.ReadLine(), out int continueChoice))
                {
                    if (continueChoice == 1)
                    {
                        continuesearch = true;
                    }
                }
                if (continueChoice != 1)
                {
                    continuesearch = false;
                }
            }
        }
    }
}
