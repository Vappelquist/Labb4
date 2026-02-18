using Labb4.Scaffold;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb4
{
    internal class StaffADO
    {
        internal static void GetStaffMenu()
        {
            bool subMenu = true;
            Console.WriteLine("Vad vill du se?");
            Console.WriteLine("1. Generell");
            Console.WriteLine("2. Komplett");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        GetStaffGeneral();
                        break;
                    case 2:
                        GetStaffComplete();
                        break;

                    default:
                        Console.WriteLine("Felaktigt val.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Felaktig inmatning.");
            }


        }
        internal static void GetStaffGeneral()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Staff", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["Id"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}");
                }
                con.Close();
            }
        }
        internal static void GetStaffComplete()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT " +
                    "s.Id AS StaffId, " +
                    "s.Firstname, " +
                    "s.Lastname, " +
                    "t.Title, " +
                    "ht.IsHt AS HeadTeacher " +
                    "FROM Staff s " +
                    "JOIN Title t ON s.Title = T.Id " +
                    "JOIN HeadTeacher ht ON s.IsHt = ht.Id ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["StaffId"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Titel: {reader["Title"]}");
                }
            }
        }
        internal static void GetStaffGroup()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                Console.WriteLine("Vilken grupp vill du se?");
                Console.Write("Sök: ");
                string group = Console.ReadLine().ToLower();
                SqlCommand cmd = new SqlCommand(@"SELECT 
                s.Id, s.Firstname, s.Lastname, t.Title

                FROM Staff s
                JOIN Title t ON s.Title = t.Id
                WHERE t.Title LIKE @group", con);
                cmd.Parameters.AddWithValue("@group", "%" + group + "%");

                if (cmd.ExecuteScalar() == null)
                {
                    Error.ShowErrorInputSearchName();
                    return;
                }

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["Id"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Befattning: {reader["Title"]}");
                }
                con.Close();
            }
        }
        internal static void GetAllStaff()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"SELECT 
                s.Id, s.Firstname, s.Lastname, t.Title
                FROM Staff s
                JOIN Title t ON s.Title = t.Id", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["Id"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Befattning: {reader["Title"]}");
                }
                con.Close();
            }
        }
        internal static void Salary()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"WITH SalaryCalc AS (
			    SELECT
				    s.Id AS BonusId,
				    DATEDIFF(YEAR, s.StartDate, GETDATE()) * 0.01 + 1 AS Bonus

		        FROM Title t
		            JOIN BaseSalary bs ON t.Id = bs.Id
		            JOIN Staff s ON t.Id = s.Id
		        )
		        SELECT

			        s.Firstname + ' ' + s.Lastname AS Name,
			        Bonus * bs.Salary AS Salary,
                    t.Title AS Title
			

		            FROM SalaryCalc sc
                    JOIN Title t ON sc.BonusId = t.Id 
		            JOIN Staff s ON sc.BonusId = s.Id 
		            JOIN BaseSalary bs ON s.Id = bs.Id", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Title"]} | {Math.Round((decimal)reader["Salary"])}kr");
                }
                con.Close();
            }
        }
    }
}
