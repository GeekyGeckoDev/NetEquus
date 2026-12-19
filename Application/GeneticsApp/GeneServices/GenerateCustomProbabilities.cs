using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GenerateCustomProbabilities(Random rnd)
    {
        private readonly Random _rnd = rnd;

        public async Task<string> GenerateWithCustomProbability(GeneDefinition gene, float probability)
        {

            string allele1;

            var wildtype = WildtypeService.GetWildtypeAllele(gene);

            var otherAlleles = gene.Alleles
               .Where(a => a != wildtype)
               .ToList();

            if (_rnd.NextDouble() < probability)
                allele1 = wildtype;

            else
            {
                if (otherAlleles.Count == 0)
                {
                    allele1 = wildtype;

                }

                int index = _rnd.Next(otherAlleles.Count);
                allele1 = otherAlleles[index];
            }

            return allele1;

        }
    }
}
