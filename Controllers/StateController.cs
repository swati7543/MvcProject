using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Models;
using MvcProject.Services;

namespace MvcProject.Controllers
{

    public class StateController : Controller
    {
        private readonly StateService _stateService;


        public StateController(StateService stateService)
        {
            _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
        }
        public IActionResult Index()
        {
            IEnumerable<StateViewModel> states = _stateService.GetStates();

            return View(states);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StateViewModel state)
        {
            if (!ModelState.IsValid)
            {
                return View(state);
            }
            bool result = _stateService.CreateState(state);
            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            return View();
        }


    }
}
