using Domain.Entities.Breeds;
using Shared.Dtos.BreedDtos;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.BreedDtos.BreedDto;

namespace Application.BreedApp.IBreedServices
{
    public interface IBreedGetService
    {
        Task<List<BreedInfoDto>> GetAllBreedsAsync();


        Task<Breed?> GetBreedByIdAsync(Guid breedId);

    }
}
