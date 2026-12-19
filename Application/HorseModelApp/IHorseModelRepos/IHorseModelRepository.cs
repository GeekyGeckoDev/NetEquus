using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.IHorseModelRepos
{
    public interface IHorseModelRepository
    {
        Task<HorseModel?> GetRandomByBreedAndSex(Guid breedId, string sex);
    }
}
