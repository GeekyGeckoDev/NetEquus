using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.IHorseServices
{
    public interface IHorseManager
    {
        Task HandleCreateHorseAsync(CancellationToken cancellationToken);
    }
}
