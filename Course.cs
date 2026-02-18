using System;
using System.Collections.Generic;
using System.Text;
using Labb4.Scaffold;
using Microsoft.EntityFrameworkCore;


namespace Labb4
{
    internal class Course
    {
        internal static void PrintCourse()
        {
            using var context = new SchoolContext();
            var Courses = context.Courses
                .Include(c => c.Teacher);


            foreach (var course in Courses)
            {
                Console.WriteLine($"{course.Course1}, Lärare: {course.Teacher?.Firstname} {course.Teacher?.Lastname}");

            }
            Console.ReadKey();
        }
    }
}
