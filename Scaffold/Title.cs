using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Title
{
    public int Id { get; set; }

    public string Title1 { get; set; } = null!;

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
