using Domain.Entities.Horse;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers.HorseMappers
{
    public static class AppereanceMapper
    {
        public static AppearanceDto ToDto (HorseAppearance appearance)
        {
            var baseColor = appearance.Layers.FirstOrDefault(l => l.Category == "Base");

            return new AppearanceDto
            {
                BaseColor = baseColor.AssetKey,
                Lineart = appearance.Lineart,
                Mane = appearance.HairLayer.AssetKeyMane,
                Tail = appearance.HairLayer.AssetKeyTail





            };
        }
    }
}
