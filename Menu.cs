using System;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Text;
using System.Xml;
using Labb4.Scaffold;
using Microsoft.EntityFrameworkCore;


namespace Labb4
{
    internal class Menu
    {
        public void ShowMainMenu()
        {
            bool continueMenu = true;
            while (continueMenu)
            {
                Console.Clear();
                Console.WriteLine("Vilken del vill du börja i?");
                Console.WriteLine("1. Elev");
                Console.WriteLine("2. Personal");
                Console.WriteLine("3. Kurser");
                Console.WriteLine("4. Stäng av");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            ShowStudentMenu();
                            break;
                        case 2:
                            ShowStaffMenu();
                            break;
                        case 3:
                            Course.PrintCourse();
                            break;
                        case 4:
                            Console.WriteLine("Programmet avslutas...");
                            continueMenu = false;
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
        }
        internal void ShowStudentMenu()
        {
            Console.Clear();
            bool subMenu = true;
            while (subMenu)
            {
                Console.Clear();

                Console.WriteLine("Välj alternativ");
                Console.WriteLine("1. Sök");
                Console.WriteLine("2. Visa alla elever");
                Console.WriteLine("3. Visa betyg");
                Console.WriteLine("4. Sätt betyg");
                Console.WriteLine("5. Avbryt");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    Students students = new Students();
                    switch (choice)
                    {
                        case 1:
                            //Search for students
                            StudentADO.StudentSearch();
                            break;
                        case 2:
                            //Show all students
                            students.PrintAll();
                            break;
                        case 3:
                            //Show all grades
                            StudentADO.PrintGrades();
                            break;
                        case 4:
                            StudentADO.SetGrades();
                            break;
                        case 5:
                            //Step back
                            subMenu = false;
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

        }
        internal void ShowStaffMenu()
        {
            Console.Clear();
            bool subMenu = true;
            while (subMenu)
            {
                Console.WriteLine("Välj alternativ");
                Console.WriteLine("1. Skriv ut lärare");
                Console.WriteLine("2. Visa efter befattning");
                Console.WriteLine("3. Visa alla lärare");
                Console.WriteLine("4. Visa lön");
                Console.WriteLine("5. Snitt lön");
                Console.WriteLine("6. Visa allas löner");
                Console.WriteLine("6. Avbryt");


                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            StaffADO.GetStaffMenu();
                            break;
                        case 2:
                            StaffClass.StaffGroup();
                            break;
                        case 3:
                            StaffADO.GetAllStaff();
                            break;
                        case 4:
                            StaffADO.BaseSalary();
                            break;
                        case 5:
                            StaffADO.AverageSalary();
                            break;
                        case 6:
                            StaffADO.Salary();
                            break;

                        case 7:
                            subMenu = false;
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
        }
    }
}