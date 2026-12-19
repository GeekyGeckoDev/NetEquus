using Domain.Entities.Genetics;
using Shared.Dtos.GeneticDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.IGeneServices
{
    public interface IGeneDefinitionsService
    {
        Task CreateGeneDefinitionAsync(GeneDefinition dto);

        Task<List<GeneDefinition>> GetAllGeneDefinitionsAsync();
    }
}
