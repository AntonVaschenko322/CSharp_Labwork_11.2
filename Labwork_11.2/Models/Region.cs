using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Labwork_11._2.Models;

public partial class Region
{
    public int RegionId { get; set; }

    public string RegionDescription { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
