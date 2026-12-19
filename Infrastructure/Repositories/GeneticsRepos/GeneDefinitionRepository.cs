using Application.GeneticsApp.IGeneRepos;
using Domain.Entities.Genetics;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.GeneticsRepos
{
    public class GeneDefinitionRepository : IGeneDefinitionRepository
    {
        private readonly NetEquusDbContext _context;

        public GeneDefinitionRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task CreateGeneDefinitionAsync(GeneDefinition definition)
        {
            await _context.GeneDefinitions.AddAsync(definition);
        }

        public async Task<List<GeneDefinition>> GetAllGeneDefinitionsAsync()
        {
            return [.. _context.GeneDefinitions];


        }
    }
}
