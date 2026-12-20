using Application.HorseApp.IHorseServices;
using Application.HorseApp.ImageGeneration;
using Application.HorseModelApp.IModelHorseServices;
using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.HorseServices
{
    public class HorseImageInitiliazationService : IHorseImageInitiliazationService
    {
        private readonly IBaseColorService _baseColor;

        private readonly IHorseModelService _modelService;

        private readonly IHairColorService _hairColorService;

        public HorseImageInitiliazationService(IBaseColorService baseColor, IHorseModelService modelService, IHairColorService hairColorService )
        {
            _baseColor = baseColor;
            _modelService = modelService;
            _hairColorService = hairColorService;
        }

        public async void InitializeHorseAppearanceAsync (Horse horse)
        {
            var model = await _modelService.GetRandomByBreedAndSex(horse.BreedId, horse.Sex);

            var phenoType = await _baseColor.GetImageByBaseColor(model.ModelId, horse.GeneCollection);


            List<AppearanceLayer> Layers = new List<AppearanceLayer>();

            var baseLayer = new AppearanceLayer
            {
                AssetKey = phenoType.Coat,
                Opacity = 100,
                Category = "Base"


            };

            Layers.Add(baseLayer);

            var hair = new HairLayer
            {
                AssetKeyMane = phenoType.Mane,
                AssetKeyTail = phenoType.Tail
            };

            var horseAppereance = new HorseAppearance
            {
                AppearanceId = new Guid(),
                HorseModelId = model.ModelId,
                BaseCoat = phenoType.BaseCoat,
                Layers = Layers,
                HairLayer = hair,
                Lineart = model.Lineart

                


            };

            horse.HorseAppearance = horseAppereance;

        }
    }
}
