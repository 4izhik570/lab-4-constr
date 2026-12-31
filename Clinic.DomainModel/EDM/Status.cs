using System;
using System.Collections.Generic;

namespace Clinic.DomainModel.EDM;

public partial class Status
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
