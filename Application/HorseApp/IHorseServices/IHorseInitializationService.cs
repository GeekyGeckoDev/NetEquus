using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.IHorseServices
{
    public interface IHorseInitializationService
    {
        Task<Horse> InitializeHorseAsync();
    }
}
