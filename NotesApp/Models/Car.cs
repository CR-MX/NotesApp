using System;
using System.Collections.Generic;

namespace NotesApp.Models;

public partial class Car
{
    public int IdCar { get; set; }

    public string? Model { get; set; }

    public string? Year { get; set; }

    public int? IdBrand { get; set; }

    public virtual Brand? oBrand { get; set; }
}
