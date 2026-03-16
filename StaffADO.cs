using Microsoft.Data.SqlClient;

namespace Labb4
{
    internal class StaffADO
    {
        internal static void GetStaffMenu()
        {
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
                    "JOIN Title t ON s.Title = t.Id " +
                    "JOIN HeadTeacher ht ON s.IsHt = ht.Id ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["StaffId"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Titel: {reader["Title"]}");
                    Console.WriteLine($"ID: {reader["StaffId"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Titel: {reader["Title"]}, Mentor: {reader["HeadTeacher"]}");
                }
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

                SqlCommand cmd = new SqlCommand(@"
        SELECT
            s.Firstname + ' ' + s.Lastname AS Name,
            t.Title,
            ROUND((DATEDIFF(YEAR, s.StartDate, GETDATE()) * 0.01 + 1) * bs.Salary, 0) AS Salary
        FROM Staff s
        JOIN Title t ON s.Title = t.Id
        JOIN BaseSalary bs ON t.Id = bs.Id
        ", con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Name"]} | {reader["Title"]} | {reader["Salary"]} kr");
                }

                con.Close();
            }
        }
        
        internal static void BaseSalary()
        {

            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                SELECT
                    t.Title, 
                    bs.Salary
                FROM Title t
                    JOIN BaseSalary bs ON t.Id = bs.Id
                ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Title"]}   |   {reader["Salary"]}kr");
                }
                con.Close();
            }
        }
        internal static void AverageSalary()
        {
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
            WITH SalaryCalc AS (
		    SELECT 
			DATEDIFF(YEAR, s.StartDate, GETDATE()) * 0.01 + 1 AS Bonus,
			t.Id AS Title,
			s.Id AS Id
		FROM Staff s
		JOIN Title t on s.Title = t.Id
		),
		SalaryCount as (
			SELECT

			Sc.Bonus * bs.Salary AS Pay,
			t.Id AS Id

		FROM SalaryCalc sc

		JOIN Staff s ON sc.Id = s.Id
		JOIN BaseSalary bs ON sc.Title = bs.Id
		JOIN Title t ON sc.Title = t.Id
			)
		
		SELECT
        t.Title AS Title,
		ROUND(AVG(sc.Pay), 0) AS Pay
		FROM SalaryCount sc
        JOIN Title t ON sc.Id = t.Id
		GROUP BY sc.Id, t.Title

                
                ", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Title"]} {reader["Pay"]}");
                }
                con.Close();
            }
        }

    }
}
