using Application.HorseModelApp.IHorseModelRepos;
using Domain.Entities.HorseModels;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.HorseModelRepos
{
    public class HorseModelRepository : IHorseModelRepository
    {
        private readonly NetEquusDbContext _context;

        public HorseModelRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task<HorseModel?> GetRandomByBreedAndSex(Guid breedId, string sex)
        {
            return  _context.HorseModels
                .Where(hm => hm.BreedId == breedId && hm.Sex == sex)
                .OrderBy(hm => Guid.NewGuid())
                .FirstOrDefault();
        }
    }
}
