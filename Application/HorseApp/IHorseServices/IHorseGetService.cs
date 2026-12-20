using Domain.Entities.Horse;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Application.HorseApp.IHorseServices
{
    public interface IHorseGetService
    {
        Task<Horse?> GetHorseByIdAsync(Guid horseId);

        Task<List<HorseInfoDto>> GetMaresAsync();

        Task<List<HorseInfoDto>> GetStallionsAsync();

        Task<List<HorseInfoDto>> GetRandomHorsesAsync();


    }
}
