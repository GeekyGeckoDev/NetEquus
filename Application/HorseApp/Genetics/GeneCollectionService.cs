using Application.HorseApp.IHorseRepos;
using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.Genetics
{
    public class GeneCollectionService : IGeneCollectionService
    {
        private readonly IGeneCollectionRepository _collectionRepository;

        public GeneCollectionService(IGeneCollectionRepository collectionRepository)
        {
            _collectionRepository = collectionRepository;
        }

        public async Task CreateGeneCollectionAsync (GeneCollection geneCollection)
        {
            await _collectionRepository.CreateGeneCollectionAsync(geneCollection);
        }
    }
}
