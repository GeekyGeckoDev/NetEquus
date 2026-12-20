using Application.HorseModelApp.IHorseModelRepos;
using Application.HorseModelApp.IModelHorseServices;
using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.HorseModelServices
{
    public class HairColorService : IHairColorService
    {
        private readonly IHairColorRepository _repository;

        public HairColorService(IHairColorRepository repository)
        {
            _repository = repository;
        }

        public async Task<HairColor> GetTailByPhenoType(Guid modelId, string tailColor)
        {
            return await _repository.GetTailByPhenoType(modelId, tailColor);
        }

        public async Task<HairColor> GetManeByPhenoType (Guid modelId, string maneColor)
        {
            return await _repository.GetManeByPhenoType(modelId, maneColor);
        }
    }
}
