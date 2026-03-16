using Microsoft.Data.SqlClient;
using System.Data;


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
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM Student WHERE Id = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = choice;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine($"ID: {reader["Id"]}, Namn: {reader["Firstname"]} {reader["Lastname"]}, Klass: {reader["Sclass"]}");
                            }
                            else
                            {
                                Console.WriteLine("Ingen elev hittades med det ID:t.");
                            }
                            reader.Close();
                        }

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
                Console.WriteLine("3. Avsluta");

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
            using (SqlConnection con = new SqlConnection(
                "Server=localhost;Database=School;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("EXEC GradeAvr", con);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"Ämne: {reader["Kurs"]}, " +
                        $"Snittbetyg: {reader["Snitt"]}," +
                        $" Minsta betyg: {reader["Minsta"]}, " +
                        $"Största betyg: {reader["Största"]}");
                }
                reader.Close();
                con.Close();
                Console.ReadKey();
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
                        Console.WriteLine($"Ämne: {reader["Course"]}, Betyg: {reader["Grade"]}");
                        while (reader.Read())
                        {
                            Console.WriteLine($"Ämne: {reader["Course"]}, Betyg: {reader["Grade"]}");
                        }
                    }
                    reader.Close();
                    Console.ReadKey();
                }
                else
                {
                    Error.ShowErrorInput();
                }

                con.Close();
            }
        }
        internal static void SetGrades()
        {
            bool success = true;
            int studentId = 0;
            int courseId = 0;
            int gradeId = 0;
            using (SqlConnection con = new SqlConnection("Server=localhost;Database=School;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                con.Open();
                Console.WriteLine("Vilken elev vill du sätta betyg på?");
                Console.WriteLine("Vem vill du ändra betyg på?");
                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    studentId = choice;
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
                        Console.WriteLine($"Ämne: {reader["Course"]}, Betyg: {reader["Grade"]}");

                        while (reader.Read())
                        {
                            Console.WriteLine($"Ämne: {reader["Course"]}, Betyg: {reader["Grade"]}");
                        }
                    }
                    reader.Close();

                    Console.ReadKey();
                }
                else
                {
                    Error.ShowErrorInput();
                    success = false;
                }
                if (success)
                {
                    Console.WriteLine("Välj ämne:");
                    Console.WriteLine("Vilket ämne?");
                    SqlCommand cmd = new SqlCommand(
                        @"SELECT c.Course, c.Id
                    FROM Course c", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"]} - {reader["Course"]}");
                    }
                    if (int.TryParse(Console.ReadLine(), out int courseChoice))
                    {
                        courseId = courseChoice;
                    }
                    reader.Close();
                }
                else { Error.ShowErrorInput(); }
                if (success)
                {
                    Console.WriteLine("Välj betyg");
                    SqlCommand cmd = new SqlCommand(@"SELECT * FROM Grades", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"]} - {reader["Grade"]}");
                    }
                    if (int.TryParse(Console.ReadLine(), out int GradeChoice))
                    {
                        gradeId = GradeChoice;
                    }
                    reader.Close();
                }
                if (success)
                {

                    SqlTransaction transaction = con.BeginTransaction();
                    try
                    {
                        SqlCommand cmd = new SqlCommand(
                            @"UPDATE FinalGrades
                                SET GradeId = @grade
                                WHERE StudentId = @studentId
                                AND CourseId = @course", con, transaction);
                        cmd.Parameters.AddWithValue("@grade", gradeId);
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@course", courseId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            transaction.Rollback();
                            Error.ShowErrorGradeNotFound();
                        }
                        else
                        {
                            transaction.Commit();
                            Console.WriteLine("Lyckat! Databas uppdaterad");
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        Error.ShowErrorIDK();
                    }

                }
                else { Error.ShowErrorInput(); }


                //Console.WriteLine($"{grade}, {id}, {course}");
                Console.ReadLine();
            }

        }
    }
}