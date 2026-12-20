using Domain.Entities.Horse;
using Domain.Enums;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Application.HorseApp.IHorseRepos
{
    public interface IHorseGetRepository
    {
        Task<Horse?> GetHorseByIdAsync(Guid horseId);

        Task<List<HorseInfoDto>> GetRandomHorsesAsync(int count = 3);

        Task<List<HorseInfoDto>> GetHorsesBySexAsync(string sex);

    }
}
