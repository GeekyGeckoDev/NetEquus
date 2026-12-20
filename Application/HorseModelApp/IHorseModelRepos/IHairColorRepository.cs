using Domain.Entities.HorseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseModelApp.IHorseModelRepos
{
    public interface IHairColorRepository
    {

        Task<HairColor> GetTailByPhenoType(Guid modelId, string tailMane);
        Task<HairColor> GetManeByPhenoType(Guid modelId, string maneColor);
    }
}
