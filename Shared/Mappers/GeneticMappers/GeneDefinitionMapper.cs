using Domain.Entities.Genetics;
using Shared.Dtos.GeneticDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Mappers.GeneticMappers
{
    public static class GeneDefinitionMapper
    {
        public static GeneDefinition ToNewEntitty(GeneDefinitionCreateDto dto)
        {
            return new GeneDefinition
            {
                Name = dto.Name,
                FullName = dto.FullName,
                Locus = dto.Locus,
                Alleles = dto.Alleles,
                DominanceOrder = dto.DominanceOrder,
                InheritancePattern = dto.InheritancePattern.ToString(),
                Description = dto.Description,
                Effects = dto.Effects

            };
        }
    }
}
