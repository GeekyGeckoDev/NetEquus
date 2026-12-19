using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.Genetics
{
    public interface IGeneCollectionService
    {
        Task CreateGeneCollectionAsync(GeneCollection geneCollection);
    }
}
