using Application.HorseApp.Genetics.PhenotypeHelpers;
using Application.HorseModelApp.IModelHorseServices;
using Domain.Entities.Horse;
using Domain.Entities.HorseModels;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.ImageGeneration
{
    public class BaseColorService : IBaseColorService
    {
        private readonly BaseColor _baseColor;

        private readonly IBaseCoatService _coatService;

        public BaseColorService(BaseColor baseColor, IBaseCoatService coatService)
        {
            _baseColor = baseColor;
            _coatService = coatService;
        }

        public async Task<CoatColor> GetImageByBaseColor (Guid modelId, GeneCollection genes)
        {

            var pheno = new PhenoTypeDto();

            pheno = await _baseColor.DetermineBaseColor(genes, pheno);

            return await _coatService.GetByPhenoType(modelId, pheno.PhenoType);
            

        }


    }
}
