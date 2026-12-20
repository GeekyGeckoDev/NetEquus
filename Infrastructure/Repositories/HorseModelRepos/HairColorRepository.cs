using Application.HorseModelApp.IHorseModelRepos;
using Domain.Entities.HorseModels;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.HorseModelRepos
{
    public class HairColorRepository : IHairColorRepository
    {
        private readonly NetEquusDbContext _context;

        public HairColorRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task<HairColor> GetTailByPhenoType (Guid modelId, string tailColor)
        {
            return _context.HairColors
                .Where(hc => hc.ModelId == modelId && hc.Color == tailColor && hc.Category == "Tail")
                .FirstOrDefault();


        }


        public async Task<HairColor> GetManeByPhenoType(Guid modelId, string maneColor)
        {
            return _context.HairColors
                .Where(hc => hc.ModelId == modelId && hc.Color == maneColor && hc.Category == "Mane")
                .FirstOrDefault();


        }
    }
}
