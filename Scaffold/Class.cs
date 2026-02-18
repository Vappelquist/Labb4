using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Class
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Year { get; set; }

    public int Hteacher { get; set; }

    public virtual Title HteacherNavigation { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
