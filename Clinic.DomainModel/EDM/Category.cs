using System;
using System.Collections.Generic;

namespace Clinic.DomainModel.EDM;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Emp> Emps { get; set; } = new List<Emp>();
}
