using Domain.Entities.Horse;
using Domain.Entities.HorseModels;

namespace Application.HorseApp.ImageGeneration
{
    public interface IBaseColorService
    {
        Task<CoatColor> GetImageByBaseColor(Guid modelId, GeneCollection genes);
    }
}