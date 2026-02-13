using Microsoft.AspNetCore.Http.HttpResults;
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
                .Select(state => new StateDto(state.Id, state.Name, state.Code))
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
            return new StateDto(state.Id, state.Name, state.Code);

        }


        public StateDto? UpdateState(int id, CreateStateRequest request)
        {
            try
            {
                State? state = _dbContext.state.Find(id);

                if (state is null)
                {
                    return null;
                }


                bool isDuplicate = _dbContext.state.Any(s => (s.Code == request.Code ||
                s.Name==request.Name) && id != s.Id);

                if (isDuplicate)
                {
                    return null;
                }

                state.Name = request.Name;
                state.Code = request.Code;
                _dbContext.SaveChanges();
                

                
                return new StateDto(state.Id, state.Name, state.Code);
            }
            catch (Exception ex)
            {
             _logger.LogError(ex, "Error while creating a state with name {stateName} {code}.", request.Name,
              request.Code);
                return null;
            }
          
        }
        

    }
}



