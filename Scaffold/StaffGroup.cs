using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class StaffGroup
{
    public int Id { get; set; }

    public string Groupname { get; set; } = null!;

    public virtual ICollection<Title> Titles { get; set; } = new List<Title>();
}
