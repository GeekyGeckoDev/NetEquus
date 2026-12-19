using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.GeneticDtos
{
    public class GeneBreedDefinitionDto
    {
        public GeneDefinition Gene { get; set; }

        public bool Excluded { get; set; } = false;

        public float ?CustomProbability { get; set; } = null;
    }
}
