using Labb4.Scaffold;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;


namespace Labb4
{
    internal class StudentADO
    {
        internal static void StudentSearch()
        {
            Console.WriteLine("Sök elevId");
            Console.Write("Id:");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Student WHERE Id = @Id", con);
                    
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["Id"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Klass: {reader["Sclass"]}");
                    }
                    else
                    {
                        Console.WriteLine("Ingen elev hittades med det ID:t.");
                    }
                    Console.ReadKey();
                }
            }
            else
            {
                Error.ShowErrorInput();
            }
        }

        internal static void PrintGrades()
        {

            bool subMenu = true;
            while (subMenu)
            {
                Console.WriteLine("Välj alternativ");
                Console.WriteLine("1. Visa alla betyg");
                Console.WriteLine("2. Visa betyg för en specifik elev");
                Console.WriteLine("3. Visa betyg för en specifik klass");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            GetAllGrades();
                            break;
                        case 2:
                            GetGradesForStudent();
                            break;
                        case 3:
                            //GetGradesForClass();
                            break;
                        case 4:
                            Console.WriteLine("Exiting");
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
        
        internal static void GetAllGrades()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EXEC GradeAvr", con);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"Ämne: {reader["Kurs"]}, Snittbetyg: {reader["Snitt"]}, Minsta betyg: {reader["Minsta"]}, Största betyg: {reader["Största"]}");
                }
                Console.ReadKey();
                con.Close();
            }
        }
        internal static void GetGradesForStudent()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                Console.WriteLine("Vilken elev vill du visa?");
                Console.Write("Id: ");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    SqlCommand cmd = new SqlCommand(@"SELECT s.Id, s.Firstname, s.Lastname, g.Grade, c.Name, co.Course
                    FROM Student s 
                    JOIN FinalGrades fg ON s.Id = fg.StudentId
                    JOIN Grades g On fg.GradeId = g.Id
                    JOIN Class c ON s.Sclass = c.Id 
                    JOIN Course co ON fg.CourseId = co.Id 
                    WHERE s.Id = @studentId", con);
                    cmd.Parameters.AddWithValue("@studentId", choice);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Console.WriteLine($" {reader["Id"]} | {reader["Firstname"]} {reader["Lastname"]} | {reader["Name"]}");
                    }
                    while (reader.Read())
                    {
                        Console.WriteLine($"Ämne: {reader["Course"]}, Betyg: {reader["Grade"]}");
                    }
                    Console.ReadKey();
                }
                else
                {
                    Error.ShowErrorInput();
                }
                con.Close();
            }
        }


    }
}
