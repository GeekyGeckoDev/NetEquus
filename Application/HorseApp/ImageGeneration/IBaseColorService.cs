using Domain.Entities.Horse;
using Domain.Entities.HorseModels;
using Shared.Dtos.HorseDtos;

namespace Application.HorseApp.ImageGeneration
{
    public interface IBaseColorService
    {
        Task<ImageLayersDto> GetImageByBaseColor(Guid modelId, GeneCollection genes);
    }
}