using Domain.Entities.Breeds;
using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.IGeneServices
{
    public interface IGeneRegistryService
    {
        Task<GeneCollection> GenerateGeneCollectionAsync(Breed breed);
    }
}
