using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.IHorseModelRepos
{
    public interface IBaseCoatRepository
    {
        Task<CoatColor> GetByPhenoType(Guid modelId, string baseColor);
    }
}
