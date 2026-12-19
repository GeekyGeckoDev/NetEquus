using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GenerateAllele
    {
        public async Task<string> RandomKitAlleleAsync (GeneDefinition gene)
        {
            Random rnd = new();

            var roll = rnd.NextDouble();

            if (roll < 0.80)
            {
                return "n";
            }

            else if (0.80 > roll && roll < 0.88)
            {
                return "Sb1";
            }

            else if (roll < 0.98)
            {
                return "To";

            }

            else
            {
                List<string> alleles = new();

                foreach (string allele in gene.Alleles)
                {
                    if (allele.StartsWith("W"))
                    {
                        alleles.Add(allele);
                    }
                }

                int index = rnd.Next(alleles.Count);

                return alleles[index];

            }
        }
    }
}
