using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class FinalGrade
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int GradeId { get; set; }

    public int Teacher { get; set; }

    public DateOnly GradeDate { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Grade Grade { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Staff TeacherNavigation { get; set; } = null!;
}
