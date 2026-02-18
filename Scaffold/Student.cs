using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Student
{
    public int Id { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public int Phone { get; set; }

    public int Sclass { get; set; }

    public virtual ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();

    public virtual Class SclassNavigation { get; set; } = null!;
}
