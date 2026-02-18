using System;
using System.Collections.Generic;

namespace Labb4.Scaffold;

public partial class BaseSalary
{
    public int Salary { get; set; }

    public int Id { get; set; }

    public virtual Title IdNavigation { get; set; } = null!;
}
