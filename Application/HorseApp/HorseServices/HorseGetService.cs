using Application.HorseApp.IHorseRepos;
using Application.HorseApp.IHorseServices;
using Domain.Entities.Horse;
using Domain.Enums;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Application.HorseApp.HorseServices
{
    public class HorseGetService : IHorseGetService
    {
        private readonly IHorseGetRepository _repository;

        public HorseGetService(IHorseGetRepository repository)
        {
            _repository = repository;
        }

        public async Task<Horse?> GetHorseByIdAsync (Guid horseId)
        {
            return await _repository.GetHorseByIdAsync (horseId);
        }

        public async Task<List<HorseInfoDto>> GetMaresAsync()
        {
            return await _repository.GetHorsesBySexAsync("Mare");
        }

        public async Task<List<HorseInfoDto>> GetStallionsAsync()
        {
            return await _repository.GetHorsesBySexAsync("Stallion");
        }


        public async Task<List<HorseInfoDto>> GetRandomHorsesAsync()
        {
            return await _repository.GetRandomHorsesAsync();
        }
    }
}
