using Microsoft.EntityFrameworkCore;
using MvcProject.Data;
using MvcProject.Models;

namespace MvcProject.Services
{
    public class CityService
    {
        private readonly AppDbContext _dbContext;
        public CityService(AppDbContext dbContext)
        {
            _dbContext= dbContext;
        }
        public IEnumerable<CityViewModel> GetCity()

        {
            IEnumerable<CityViewModel> city = _dbContext.city.Include(c => c.State)
                .Select(c => new CityViewModel
                {
                    CityName = c.CityName,
                    Id = c.Id,
                    StateId = c.StateId,
                    StateName=c.State.Name
                }).ToList();
            return city;
        }

    }
}
