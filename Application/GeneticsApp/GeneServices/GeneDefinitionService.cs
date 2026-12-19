using Application.GeneticsApp.IGeneRepos;
using Application.GeneticsApp.IGeneServices;
using Domain.Entities.Genetics;
using Shared.Dtos.GeneticDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GeneDefinitionService : IGeneDefinitionsService
    {
        private readonly IGeneDefinitionRepository _repository;

        public GeneDefinitionService(IGeneDefinitionRepository repository)
        {
            _repository = repository;
        }
        public async Task CreateGeneDefinitionAsync(GeneDefinition gene)
        {
            await _repository.CreateGeneDefinitionAsync(gene);

        }

        public async Task<List<GeneDefinition>> GetAllGeneDefinitionsAsync()
        {
            return await _repository.GetAllGeneDefinitionsAsync();
        }

    }
}
