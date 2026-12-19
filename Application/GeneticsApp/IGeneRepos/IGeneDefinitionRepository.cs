using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.IGeneRepos
{
    public interface IGeneDefinitionRepository
    {
        Task CreateGeneDefinitionAsync(GeneDefinition definition);
        Task<List<GeneDefinition>> GetAllGeneDefinitionsAsync();
    }
}
