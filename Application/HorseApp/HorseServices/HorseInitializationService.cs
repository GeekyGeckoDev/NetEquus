using Application.BreedApp.IBreedServices;
using Application.GeneticsApp.IGeneServices;
using Application.HorseApp.IHorseServices;
using Application.HorseApp.InfoGeneration;
using Domain.Entities.Horse;
using Domain.Enums;
using Shared;
using Shared.Mappers.HorseMappers;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Application.HorseApp.HorseServices
{
    public class HorseInitializationService : IHorseInitializationService
    {
        private readonly RandomHorseName _randomHorseName;
        private readonly HorseGenderGenerator _randomGenderGenerator;
        private readonly RandomHorseBreed _randomHorseBreed;
        private readonly HorseHeightGenerator _randomHorseHeightGenerator;

        private readonly IBreedGetService _breedGetService;
        private readonly IGeneRegistryService _registry;

        public HorseInitializationService(RandomHorseName randomHorseName, HorseGenderGenerator horseGenderGenerator, RandomHorseBreed randomHorseBreed, HorseHeightGenerator randomHorseHeightGenerator, IGeneRegistryService registry, IBreedGetService breedGetService)
        {
            _randomHorseName = randomHorseName;
            _randomGenderGenerator = horseGenderGenerator;
            _randomHorseBreed = randomHorseBreed;
            _randomHorseHeightGenerator = randomHorseHeightGenerator;
            _registry = registry;
            _breedGetService = breedGetService;

        }

        public async Task<Horse> InitializeHorseAsync ()
        {
            var sex = _randomGenderGenerator.RandomSex();

            var name = await _randomHorseName.HorseNameRandomizer(sex.ToString());

            var birthdate = CalculateHorseAge.CalculateBirthdate(4);

            var breedDto = await _randomHorseBreed.RandomBreed();

            var breed = await _breedGetService.GetBreedByIdAsync(breedDto.BreedId);

            var height = await _randomHorseHeightGenerator.GenerateHorseHeightByBreed(breed.MinHeight, breed.MaxHeight);


            var horseDto = new HorseGenerationDto
            {
                HorseName = name,

                Birthday = birthdate,

                HorseSex = sex.ToString(),

                Height = height,

            };

            var horse = HorseMapper.ToNewHorse(horseDto);

            horse.Breed = breed;
            horse.BreedId = breed.BreedId;

            horse.GeneCollection = await _registry.GenerateGeneCollectionAsync(horse.Breed);

            return horse;


        }



    }
}
