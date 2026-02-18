using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Course
{
    public string? Course1 { get; set; }

    public int Id { get; set; }

    public int? TeacherId { get; set; }

    public virtual ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();

    public virtual Staff? Teacher { get; set; }
}
