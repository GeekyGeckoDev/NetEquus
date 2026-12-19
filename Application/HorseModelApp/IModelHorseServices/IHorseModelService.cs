using Domain.Entities.HorseModels;

namespace Application.HorseModelApp.IModelHorseServices
{
    public interface IHorseModelService
    {
        Task<HorseModel> GetRandomByBreedAndSex(Guid breedId, string sex);
    }
}