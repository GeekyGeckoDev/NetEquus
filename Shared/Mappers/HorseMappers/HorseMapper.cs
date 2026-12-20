using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Shared.Mappers.HorseMappers
{
    public class HorseMapper
    {
        public static Horse ToNewHorse(HorseGenerationDto dto)
        {
            return new Horse
            {
                Name = dto.HorseName,
                BirthDate = dto.Birthday,
                Sex = dto.HorseSex.ToString(),
                Height = dto.Height


            };


        }

        public static Horse ToHorse(HorseInfoDto dto)
        {
            return new Horse
            {
                Name = dto.HorseName,
                Breed = BreedMapper.ToBreed(dto.HorseBreed),
                Sex = dto.HorseSex.ToString(),
                Height = dto.Height,
                BirthDate = dto.Birthday,


            };


        }

        public static HorseInfoDto horseInfoDto(Horse horse)
        {
            return new HorseInfoDto
            {
                HorseId = horse.HorseId,
                HorseName = horse.Name,
                HorseBreed = BreedMapper.ToInfoDto(horse.Breed),
                Image  = AppereanceMapper.ToDto(horse.HorseAppearance),
                HorseSex = horse.Sex,
                Height = horse.Height,
                Birthday = horse.BirthDate,
                Age = CalculateHorseAge.CalculateHorseAgeMapper(horse)
            };
        }

    }
}
