using Application.HorseModelApp.IHorseModelRepos;
using Application.HorseModelApp.IModelHorseServices;
using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.HorseModelServices
{
    public class HorseModelService : IHorseModelService
    {
        private readonly IHorseModelRepository _repository;

        public HorseModelService(IHorseModelRepository repository)
        {
            _repository = repository;
        }

        public async Task<HorseModel> GetRandomByBreedAndSex (Guid breedId, string sex)
        {
            return await _repository.GetRandomByBreedAndSex(breedId, sex);
        }
    }
}
