using Application.HorseApp.IHorseRepos;
using Domain.Entities.Horse;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shared.Dtos.HorseDtos;
using Shared.Mappers;
using Shared.Mappers.HorseMappers;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Infrastructure.Repositories.HorseRepos
{
    public class HorseGetRepository : IHorseGetRepository
    {
        private readonly NetEquusDbContext _context;

        public HorseGetRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task<Horse?> GetHorseByIdAsync (Guid horseId)
        {
            return await _context.Horses
                .Include(h => h.Breed)
                .Include(h => h.HorseAppearance)
                .Include(h => h.GeneCollection)
                .FirstOrDefaultAsync(h => h.HorseId == horseId);
        }

        public async Task<List<HorseInfoDto>> GetRandomHorsesAsync(int count = 3)
        {
            var horses = await _context.Horses
            .Include(h => h.Breed)
            .Include(h => h.HorseAppearance)

            .Include(h => h.GeneCollection)

            .OrderBy(h => Guid.NewGuid())
            .Take(count)
            .ToListAsync();

            return horses
                .Select(HorseMapper.horseInfoDto)
                .ToList();
        }

        public async Task<List<HorseInfoDto>> GetHorsesBySexAsync(string sex)
        {
            var list = await _context.Horses
                .Where(h => h.Sex == sex)
                .Include(h => h.Breed)
                .ToListAsync();

            return list
                .Select(HorseMapper.horseInfoDto)
                .ToList();
        }

      
        
    }
}
