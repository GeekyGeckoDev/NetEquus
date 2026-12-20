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

        public HorseImageInitiliazationService(IBaseColorService baseColor, IHorseModelService modelService)
        {
            _baseColor = baseColor;
            _modelService = modelService;
        }

        public async void InitializeHorseAppearanceAsync (Horse horse)
        {
            var model = await _modelService.GetRandomByBreedAndSex(horse.BreedId, horse.Sex);

            var baseColor = await _baseColor.GetImageByBaseColor(model.ModelId, horse.GeneCollection);

            List<AppearanceLayer> Layers = new List<AppearanceLayer>();

            var baseLayer = new AppearanceLayer
            {
                AssetKey = baseColor.Image,
                Opacity = 100,
                Category = "Base"


            };

            Layers.Add(baseLayer);

            var hair = new HairLayer
            {
                AssetKeyMane = "test",
                AssetKeyTail = "test"
            };

            var horseAppereance = new HorseAppearance
            {
                AppearanceId = new Guid(),
                HorseModelId = model.ModelId,
                BaseCoat = baseColor.Color,
                Layers = Layers,
                HairLayer = hair,
                Lineart = model.Lineart

                


            };

            horse.HorseAppearance = horseAppereance;

        }
    }
}
