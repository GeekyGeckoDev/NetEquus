using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class CountAlleles
    {
        public async Task<(string allele, int instances)> CountAllelesAsync(
        Genotype genotype, string allele)
        {
            List<string> alleles = new()
                {
                    genotype.Allele1,
                    genotype.Allele2
                };

            int count = alleles.Count(a => a == allele);

            return (allele, count);

        }

        public async Task<bool> HasAllele(Genotype genotype, string allele)
        {
            List<string> alleles = new()
            {
                 genotype.Allele1,
                 genotype.Allele2
            };

            int count = alleles.Count(a => a == allele);

            if (count == 0)
            {
                return false;
            }

            else
                return true;

        }

        public async Task<bool> IsHomozygous(Tuple<string, string> genotype, string allele)
        {
            return genotype.Item1 == genotype.Item2;
        }
    }
}
