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

    }
}
