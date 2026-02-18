using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Grade
{
    public string Grade1 { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<FinalGrade> FinalGrades { get; set; } = new List<FinalGrade>();
}
