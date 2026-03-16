using Labb4.Scaffold;
using Microsoft.EntityFrameworkCore;

namespace Labb4
{
    internal class StaffClass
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
        internal static void StaffGroup()
        {
            int amount = 0;
            using var context = new SchoolContext();
            var groups = context.StaffGroups.Select(g => g.Groupname).ToList();
            Console.WriteLine("Vilka vill du se?");
            Console.WriteLine("Lärare\n" +
                "Administration");
            string choice = Console.ReadLine().ToLower();
            var staffGroup = context.Staff
                .Include(s => s.TitleNavigation)
                .ThenInclude(t => t.Group)
                .Where
                (s => s.TitleNavigation.Group.Groupname.ToLower() == choice);
            if (staffGroup.Any())
            {
                foreach (var staff in staffGroup)
                {
                    Console.WriteLine($"ID: {staff.Id}, Namn: {staff.Firstname} {staff.Lastname}, Titel: {staff.TitleNavigation.Title1} Befattning: {staff.TitleNavigation.Group.Groupname} ");
                    amount++;
                }
                    Console.WriteLine($"I den här avdelningen finns det {amount}st anställda.");
                Console.ReadKey();
            }
            else
            {
                Error.ShowErrorInput();
                Console.ReadKey();
            }
        }
    }
}