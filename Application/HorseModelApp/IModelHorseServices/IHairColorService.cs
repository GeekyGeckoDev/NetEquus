using Domain.Entities.HorseModels;

namespace Application.HorseModelApp.IModelHorseServices
{
    public interface IHairColorService
    {
        Task<HairColor> GetTailByPhenoType(Guid modelId, string tailColor);

        Task<HairColor> GetManeByPhenoType(Guid modelId, string maneColor);
    }
}