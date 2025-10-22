using System;
using System.Collections.Generic;

namespace NotesApp.Models;

public partial class Brand
{
    public int IdBrand { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
