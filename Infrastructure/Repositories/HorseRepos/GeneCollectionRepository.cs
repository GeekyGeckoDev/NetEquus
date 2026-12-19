using Application.GeneticsApp.IGeneRepos;
using Application.HorseApp.IHorseRepos;
using Domain.Entities.Horse;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.HorseRepos
{
    public class GeneCollectionRepository : IGeneCollectionRepository
    {
        private readonly NetEquusDbContext _context;

        public GeneCollectionRepository(NetEquusDbContext context)
        {
            _context = context;
        }

        public async Task CreateGeneCollectionAsync (GeneCollection geneCollection)
        {
            await _context.GeneCollections.AddAsync(geneCollection);
        }
    }
}
