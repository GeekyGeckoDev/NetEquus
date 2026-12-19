using Shared.Dtos.GeneticDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneManagers
{
    public interface IGeneDefinitionManager
    {
        Task HandleGeneDefinitionCreateAsync(GeneDefinitionCreateDto dto, CancellationToken cancellationToken);
    }
}
