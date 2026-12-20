using Application.HorseApp.IHorseServices;
using Domain.DomainRules;
using Shared.Mappers.HorseMappers;
using System;
using System.Collections.Generic;
using System.Text;
using static Shared.Dtos.HorseDtos.HorseDto;

namespace Application.HorseApp.HorseServices
{
    public class HorseManager : IHorseManager
    {
        private readonly IHorseInitializationService _initializationService;

        private readonly IHorseCrudService _crudService;

        private readonly IHorseGetService _getService;

        private readonly IHorseImageInitiliazationService _horseImage;

        private readonly IUnitOfWork _unitOfWork;

        public HorseManager(IHorseInitializationService initializationService,IHorseCrudService crudService,IHorseImageInitiliazationService horseImage,IHorseGetService getService, IUnitOfWork unitOfWork)
        {
            _initializationService = initializationService;
            _crudService = crudService;
            _horseImage = horseImage;
            _getService = getService;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleCreateHorseAsync (CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {
                var horse = await _initializationService.InitializeHorseAsync();
                _horseImage.InitializeHorseAppearanceAsync(horse);

                await _crudService.CreateHorseAsync(horse);


            },cancellationToken);
        }

    }
}
