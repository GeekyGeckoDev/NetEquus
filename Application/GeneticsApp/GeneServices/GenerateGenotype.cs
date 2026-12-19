using Domain.Entities.Horse;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GenerateGenotype(Random? rnd)
    {
        private readonly Random _rnd = rnd;

        public async Task<GeneCollection> GenerateGenotypeBreedingAsync(GeneCollection dam, GeneCollection sire)
        {

            var geneCollection = new GeneCollection();

            foreach (var gene in dam.Genotypes)
            {
                List<string> damGene = new List<string>()
                {
                 gene.Allele1,
                 gene.Allele2
                };

                List<string> sireGene = new List<string>()
                {
                  gene.Allele1,
                  gene.Allele2
                };

                var genotype = await GenerateAllelesAsync(damGene, sireGene);
                geneCollection.Genotypes.Add(genotype);

            }

            return geneCollection;
        }
        public async Task<Genotype> GenerateAllelesAsync(List<string> dam, List<string> sire)
        {
            int index = _rnd.Next(dam.Count);

            int index2 = _rnd.Next(dam.Count);

            string allele1 = dam[index];

            string allele2 = sire[index2];

            var genotype = new Genotype
            {
                Allele1 = allele1,
                Allele2 = allele2
            };

            return genotype;

        }

    }
}
