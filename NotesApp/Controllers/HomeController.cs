using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NotesApp.Models;
using NotesApp.Models.ViewModels;

namespace NotesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbnotesContext _DBContext;

        public HomeController(DbnotesContext context)
        {
            _DBContext = context;
        }

        public IActionResult Index()
        {
            List<Car> lista = _DBContext.Cars.Include(c => c.oBrand).ToList();


            return View(lista);
        }
        [HttpGet]
        public IActionResult Car_Detalle(int idCar)
        {
            CarVM oCarVM = new CarVM()
            {
                oCar = new Car(),
                oListaBrand = _DBContext.Brands.Select(brand => new SelectListItem()
                {
                    Text = brand.Name,
                    Value = brand.IdBrand.ToString()
                }).ToList()

            };

            if (idCar != 0)
            {
                oCarVM.oCar = _DBContext.Cars.Find(idCar);
            }

            return View(oCarVM);
        }
        [HttpPost]
        public IActionResult Car_Detalle(CarVM oCarVM)
        {
            if(oCarVM.oCar.IdCar == 0)
            {
                _DBContext.Cars.Add(oCarVM.oCar);
            }else
            {
                _DBContext.Cars.Update(oCarVM.oCar);
            }

                _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Eliminar(int idCar)
        {
            Car oCar = _DBContext.Cars.Include(c => c.oBrand).Where(e => e.IdCar == idCar).FirstOrDefault();

            return View(oCar);
        }

        [HttpPost]
        public IActionResult Eliminar(Car oCar)
        {
            _DBContext.Cars.Remove(oCar);
            _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

    }
}
