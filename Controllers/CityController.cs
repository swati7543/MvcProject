using Microsoft.AspNetCore.Mvc;
using MvcProject.Models;
using MvcProject.Services;

namespace MvcProject.Controllers
{
    public class CityController : Controller
    {
        private readonly CityService _cityService;

        public CityController(CityService cityService)
        {
         _cityService = cityService ?? throw new ArgumentNullException(nameof(cityService));
        }
        public IActionResult Index()
        {
            IEnumerable<CityViewModel> city=_cityService.GetCity();

            return View(city);
        }
    }
}
