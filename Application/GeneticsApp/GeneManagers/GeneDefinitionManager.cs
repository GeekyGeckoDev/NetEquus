using Application.GeneticsApp.IGeneServices;
using Shared.Dtos.GeneticDtos;
using Shared.Mappers.GeneticMappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneManagers
{
    public class GeneDefinitionManager : IGeneDefinitionManager
    {
        private readonly IGeneDefinitionsService _definitionsService;
        private readonly IUnitOfWork _unitOfWork;

        public GeneDefinitionManager(IGeneDefinitionsService definitionsService, IUnitOfWork unitOfWork)
        {
            _definitionsService = definitionsService;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleGeneDefinitionCreateAsync (GeneDefinitionCreateDto dto, CancellationToken cancellationToken)
        {
            await _unitOfWork.ExecuteAsync(async () =>
            {
                var gene = GeneDefinitionMapper.ToNewEntitty(dto);

                await _definitionsService.CreateGeneDefinitionAsync(gene);

            }, cancellationToken); 

        }
    }
}
