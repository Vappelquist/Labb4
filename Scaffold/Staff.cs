using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Staff
{
    public int Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public bool IsHt { get; set; }

    public DateTime StartDate { get; set; }

    public int Title { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();

    public virtual HeadTeacher IsHtNavigation { get; set; } = null!;

    public virtual Title TitleNavigation { get; set; } = null!;
}
