using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class Title
{
    public int Id { get; set; }

    public string Title1 { get; set; } = null!;

    public int? GroupId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual StaffGroup? Group { get; set; }

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
