using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Horse
{
    public class GeneCollection
    {
        public ICollection<Genotype> Genotypes { get; set; } = [];
    }
}
