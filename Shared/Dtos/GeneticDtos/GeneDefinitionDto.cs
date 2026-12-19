using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.GeneticDtos
{
        public class GeneDefinitionCreateDto
        {
            public string Name { get; set; }

            public string FullName { get; set; }

            public string Locus { get; set; }

            public List<string> Alleles { get; set; } = [];

            public Dictionary<string, int> DominanceOrder { get; set; } = new();

            public InheritancePattern InheritancePattern { get; set; }

            public string Description { get; set; }

            public string Effects { get; set; }
        }
}
