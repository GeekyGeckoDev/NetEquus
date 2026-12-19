using Domain.Entities.Horse;

namespace Application.HorseApp.IHorseRepos
{
    public interface IGeneCollectionRepository
    {
        Task CreateGeneCollectionAsync(GeneCollection geneCollection);

    }
}
