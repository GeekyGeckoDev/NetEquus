using Application.HorseModelApp.IHorseModelRepos;
using Domain.Entities.HorseModels;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.HorseModelRepos
{
    public class BaseCoatRepository : IBaseCoatRepository
    {
        private readonly NetEquusDbContext _context;

        public BaseCoatRepository (NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task<CoatColor> GetByPhenoType (Guid modelId, string baseColor)
        {
            return _context.CoatColors
                .Where(cc => cc.ModelId == modelId && cc.Color == baseColor)
                .FirstOrDefault();


        }

    }
}
