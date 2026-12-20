using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.BreedDtos.BreedDto;

namespace Shared.Dtos.HorseDtos
{
    public class HorseDto
    {
        public class HorseGenerationDto
        {
            public string HorseName { get; set; }

            public DateOnly Birthday { get; set; }

            public string HorseSex { get; set; }

            public int Height { get; set; }

            public decimal EquinsValue { get; set; }



        }
        public class HorseInfoDto
        {

            public Guid HorseId { get; set; }
            public string HorseName { get; set; }

            public BreedInfoDto HorseBreed { get; set; }

            public string HorseSex { get; set; }

            public int Age { get; set; }

            public int Height { get; set; }

            public DateOnly Birthday { get; set; }

            public decimal EquinsValue { get; set; }

            public AppearanceDto Image { get; set; }

            public string? Headshot { get; set; }

            public string? SireName { get; set; }
            public string? DamName { get; set; }
            public string? GrandsireName { get; set; }


        }
    }
}
