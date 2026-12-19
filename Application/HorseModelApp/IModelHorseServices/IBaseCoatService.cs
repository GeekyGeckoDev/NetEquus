using Domain.Entities.HorseModels;

namespace Application.HorseModelApp.IModelHorseServices
{
    public interface IBaseCoatService
    {
        Task<CoatColor> GetByPhenoType(Guid modelId, string baseColor);
    }
}