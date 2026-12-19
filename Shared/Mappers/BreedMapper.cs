using Domain.Entities.Breeds;
using Shared.Dtos.BreedDtos;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.BreedDtos.BreedDto;

namespace Shared.Mappers
{
    public static class BreedMapper
    {

        public static BreedInfoDto ToDto(Breed breed)
        {
            return new BreedInfoDto
            {
                BreedName = breed.BreedName,
                BreedAbbreviation = breed.BreedAbbreviation,
                MinHeight = breed.MinHeight,
                MaxHeight = breed.MaxHeight
            };

        }

        public static Breed ToBreed(BreedInfoDto dto)
        {
            return new Breed
            {
                BreedId = dto.BreedId,
                BreedName = dto.BreedName,
                BreedAbbreviation = dto.BreedAbbreviation,
                MinHeight = dto.MinHeight,
                MaxHeight = dto.MaxHeight

            };
        }

        public static BreedInfoDto ToInfoDto(Breed breed)
        {
            return new BreedInfoDto
            {
                BreedId = breed.BreedId,
                BreedName = breed.BreedName,
                BreedAbbreviation = breed.BreedAbbreviation,
                MinHeight = breed.MinHeight,
                MaxHeight = breed.MaxHeight
            };

        }

    }
}
