using Labb4.Scaffold;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb4
{
    internal class Students
    {
        internal void PrintAll() //EF
        {
            Console.WriteLine("Vilken sort vill du ha:");
            Console.WriteLine("1. Generell");
            Console.WriteLine("2. Komplett");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        PrintGeneral();
                        break;
                    case 2:
                        //PrintComplete();
                        PrintComplete();
                        break;
                    default:
                        Error.ShowErrorInput();
                        break;
                }
            }
            else
            {
                Error.ShowErrorInput();
            }

        }
        internal static void PrintGeneral()
        {
            using (var context = new SchoolContext())
            {
                Console.WriteLine("Namn");
                var students = context.Students
                              .Include(s => s.SclassNavigation)
                              .Include(s => s.SclassNavigation.HteacherNavigation);
                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Firstname} {student.Lastname}  | {student.SclassNavigation.Name}");
                }
                Console.ReadKey();
            }
        }
        internal static void PrintComplete()
        {
            using (var context = new SchoolContext())
            {
                //var students = context.Students
                //              .Include(s => s.SclassNavigation)
                //              .Include(s => s.FinalGrades)
                //                .ThenInclude(g => g.Grade)
                //              .Include(s => s.FinalGrades);
                var students = context.Students
                    .Include(s => s.SclassNavigation)
                    .ThenInclude(s => s.HteacherNavigation)
                    .Include(s => s.FinalGrades)
                    .ThenInclude(f => f.Grade)
                    .Include(s => s.FinalGrades)
                    .ThenInclude(f => f.Course)
                    .Include(s => s.FinalGrades)
                    .ThenInclude(f => f.TeacherNavigation);

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Id}. {student.Firstname} {student.Lastname} | {student.SclassNavigation.Name}");
                    Console.WriteLine($"{student.Phone}");
                    foreach (var grade in student.FinalGrades)
                    {
                        Console.WriteLine($"   {grade.Course.Course1}: {grade.Grade.Grade1} ({grade.TeacherNavigation.Firstname} {grade.TeacherNavigation.Lastname})");
                    }
                    Console.WriteLine("\n");
                }
                Console.ReadKey();


            }
        }
        internal static void PrintSearch()
        {
            using (var context = new SchoolContext())
            {
                Console.WriteLine("Sök efter elevId:");
                if (int.TryParse(Console.ReadLine(), out int search))
                {
                    foreach (var student in context.Students.Include(s => s.SclassNavigation).Where(s => s.Id == search))
                    {
                        Console.WriteLine($"{student.Id}  | {student.Firstname} {student.Lastname} | {student.SclassNavigation.Name} | {student.Phone}");
                        Console.ReadKey();
                    }
                    if (!context.Students.Any(s => s.Id == search))
                    {
                        Error.ShowErrorInputSearchName();
                    }

                }
                else
                {
                    Error.ShowErrorInput();
                }

            }
        }
    }
}
//using (var context = new SchoolContext())
//{
//    var classes = context.Classes.ToList();
//    var students = context.Students.ToList();
//    Console.WriteLine($"Vilken klass vill du kolla över?");
//    foreach (var name in classes)
//    {
//        Console.WriteLine(name.Name);
//    }
//    string ClassChoice = Console.ReadLine().ToLower();
//    bool classExists = false;
//    foreach (var ClassName in classes)
//    {
//        if (ClassName.Name.ToLower() == ClassChoice)
//        {
//            foreach (var student in students.Where(s => s.Sclass == ClassName.Id))
//            {
//                StudentList.Add($"{student.Firstname} {student.Lastname}");
//                Console.WriteLine($"{student.Firstname} {student.Lastname}");
//                classExists = true;
//            }
//        }
//    }
//    if (!classExists)
//    {
//        Console.WriteLine("Fel input, försök igen.");
//    }

//}
