using Microsoft.AspNetCore.Mvc;
using MvcProject.Data;
using MvcProject.Dtos;
using MvcProject.Models;
using MvcProject.Services;

namespace MvcProject.Controllers
{
    [Route("/api/master/state")]

    public class StateApiController : Controller
    {
        private readonly StateService _stateService;
        public StateApiController(StateService stateService)
        {
            _stateService = stateService ;
        }

        [HttpGet]
        [Route("")]
        public IActionResult Get()
        {
            IEnumerable<StateDto> states = _stateService.GetAllStates();
            return Ok(states);
        }


        [HttpGet]
        [Route("{id:int}")]

        public IActionResult Get(int id) 
        {
            StateDto? state=_stateService.GetState(id);
            if (state == null)
            {
                return NotFound("State not found.");
            }
            return Ok(state);
        }

        [HttpPost]
        [Route("")]
        public IActionResult Create([FromBody] CreateStateRequest request)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bool result = _stateService.CreateState(request);
            return Ok(result);
        }


        [HttpPut]
        [Route("{id:int}")]
        public IActionResult Update([FromBody] CreateStateRequest request,int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           StateDto? state=_stateService.UpdateState(id,request);
            if (state == null)
            {
                return NotFound(); 
            }
            return Ok(state);
        }


        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult Delete(int id)
        {
            if(!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }


            bool isDeleted = _stateService.DeleteState(id);
            if (!isDeleted)
            {
                return NotFound(new { message = $"State with ID {id} not found or could not be deleted." });
            }

            return NoContent();

        }

        [HttpPatch]
        [Route("toggle/{id:int}")]
        public IActionResult IsActive(int id)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            bool isActivated = _stateService.ToggleStateActivation(id);
            if (!isActivated)
            {
                return NotFound();
            }
            return Ok(new { message = "Status updated successfully" }); ;

        }
    }
}
