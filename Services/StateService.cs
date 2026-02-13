using Azure.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MvcProject.Data;
using MvcProject.Dtos;
using MvcProject.Models;

namespace MvcProject.Services
{

    public class StateService
    {

        private readonly AppDbContext _dbContext;
        private readonly ILogger<StateService> _logger;

        public StateService(AppDbContext dbContext, ILogger<StateService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }
        public IEnumerable<StateViewModel> GetStates()
        {
            IReadOnlyList<StateViewModel> states = _dbContext.state
                .Select(state => new StateViewModel
                {
                    Id = state.Id,
                    StateName = state.Name,
                    Code = state.Code,

                })
                .ToArray();
            return states;
        }

        public bool CreateState(StateViewModel model)
        {
            State state = new() { Id = model.Id, Name = model.StateName, Code = model.Code };
            _dbContext.state.Add(state);
            _dbContext.SaveChanges();
            return true;
        }


        //api keliye
        public IEnumerable<StateDto> GetAllStates()
        {
            IReadOnlyList<StateDto> states = _dbContext.state
                .Select(state => new StateDto(state.Id, state.Name, state.Code,state.IsActive))
                .ToArray();
            return states;
        }

        public StateDto? GetState(int id)
        {
            State? state = _dbContext.state.Find(id);
            if (state is null)
            {
                return null;
            }
            return new StateDto(state.Id, state.Name, state.Code,state.IsActive);

        }

        public bool CreateState(CreateStateRequest request)
        {
            try
            {
                State? state = _dbContext.state.FirstOrDefault(s => s.Code == request.Code);
                if (state is not null) {
                    throw new Exception($"State with code {request.Code} already exists.");
                }
                state = new State { Name = request.Name, Code = request.Code };
                _dbContext.state.Add(state);
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating a state with name {stateName} {code}.", request.Name,
              request.Code);
                return false;
            }
            
        }
        public StateDto? UpdateState(int id, CreateStateRequest request)
        {
            try
            {
                State? state = _dbContext.state.Find(id);

                if (state is null)
                {
                    throw new Exception($"State with ID {id} not found.");
                }

                bool isDuplicate = _dbContext.state.Any(s => (s.Code == request.Code ||
                s.Name==request.Name) && id != s.Id);

                if (isDuplicate)
                {
                    throw new Exception("Duplicate entry: State name or code already exists in the system.");
                }

                state.Name = request.Name;
                state.Code = request.Code;
                _dbContext.SaveChanges();
                

                
                return new StateDto(state.Id, state.Name, state.Code,state.IsActive);
            }
            catch (Exception ex)
            {
             _logger.LogError(ex, "Error while creating a state with name {stateName} {code}.", request.Name,
              request.Code);
                return null;
            }
          
        }

        public bool DeleteState(int id)
        {
            try
            {
                var relatedData = _dbContext.city.Where(s => s.StateId == id).ToList();


                if (relatedData.Any())
                {
                    _dbContext.city.RemoveRange(relatedData);
                }



                 State? state = _dbContext.state.Find(id);
                if (state is null)
                {
                    throw new Exception($"State with ID {id} not found.");
                }
                _dbContext.state.Remove(state);
                _dbContext.SaveChanges();
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Error while creating a state with name Problem in execution of sql query.");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting a state with ID {stateId}.", id);
                return false;
            }
        }


        public bool ToggleStateActivation(int id)
        {
        try { 
            State? state = _dbContext.state.Find(id);

            if (state is null)
            {
                throw new Exception($"State with ID {id} not found.");
            }

            if (state.IsActive == true)
            {
                state.IsActive = false;
            } else
            {
                state.IsActive = true;
            }

            _dbContext.state.Update(state);
            _dbContext.SaveChanges();
            return true;

        }
              catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating a state with name.");
                return false;
            }
        }


    }
}



