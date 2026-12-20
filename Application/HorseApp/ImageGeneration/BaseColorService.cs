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

        private readonly IHairColorService _hairService;

        public BaseColorService(BaseColor baseColor, IBaseCoatService coatService, IHairColorService hairService)
        {
            _baseColor = baseColor;
            _coatService = coatService;
            _hairService = hairService;
        }

        public async Task<ImageLayersDto> GetImageByBaseColor (Guid modelId, GeneCollection genes)
        {

            var pheno = await PhenoTypeAsync(genes);

            var baseColor = await _coatService.GetByPhenoType(modelId, pheno.PhenoType);
            var mane = await _hairService.GetManeByPhenoType(modelId, pheno.ManeColor);
            var tail = await _hairService.GetTailByPhenoType(modelId, pheno.TailColor);

            return new ImageLayersDto
            {
                BaseCoat = baseColor.Color,
                Coat = baseColor.Image,
                Mane = mane.Image,
                Tail = tail.Image

            };
            

        }

        public async Task<PhenoTypeDto> PhenoTypeAsync(GeneCollection genes)
        {

            var pheno = new PhenoTypeDto();

            return await _baseColor.DetermineBaseColor(genes, pheno);

        }



    }
}
