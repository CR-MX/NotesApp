using Microsoft.AspNetCore.Mvc.Rendering;

namespace NotesApp.Models.ViewModels
{
    public class CarVM
    {
        public Car oCar { get; set; }

        public List<SelectListItem> oListaBrand { get; set; }

    }
}
