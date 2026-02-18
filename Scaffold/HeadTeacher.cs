using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class HeadTeacher
{
    public bool Id { get; set; }

    public string? IsHt { get; set; }

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
