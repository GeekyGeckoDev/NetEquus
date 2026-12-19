using Application.HorseApp.ImageGeneration;
using Application.HorseModelApp.IHorseModelRepos;
using Application.HorseModelApp.IModelHorseServices;
using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.HorseModelServices
{
    public class BaseCoatService : IBaseCoatService
    {
        IBaseCoatRepository _repository;

        public BaseCoatService(IBaseCoatRepository repository)
        {
            _repository = repository;
        }

        public async Task<CoatColor> GetByPhenoType(Guid modelId, string baseColor)
        {
            return await _repository.GetByPhenoType(modelId, baseColor);
        }
    }
}
