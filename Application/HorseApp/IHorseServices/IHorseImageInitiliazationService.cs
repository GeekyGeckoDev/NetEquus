using Domain.Entities.Horse;

namespace Application.HorseApp.IHorseServices
{
    public interface IHorseImageInitiliazationService
    {
        void InitializeHorseAppearanceAsync(Horse horse);
    }
}