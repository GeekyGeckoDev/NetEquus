using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class AlleleProbabilities (Random rnd)
    {
        private readonly Random _rnd = rnd;

        public async Task<string> Splash(GeneDefinition gene)
        {
            var roll = _rnd.NextDouble();

            if (roll < 0.975)
            {
                return "n";
            }

            else
            {
                List<string> alleles = new();

                foreach (string allele in gene.Alleles)
                {
                    if (allele != "n")
                    {
                        alleles.Add(allele);
                    }
                }

                int index = _rnd.Next(alleles.Count);

                return alleles[index];

            }

        }

        public async Task<string> Champagne(GeneDefinition gene)
        {
            var roll = _rnd.NextDouble();

            if (roll < 0.985)
                return "n";

            else
                return "Ch";

        }

        public async Task<string> Grey(GeneDefinition gene)
        {
            var roll = _rnd.NextDouble();

            if (roll < 0.84)
                return "g";
            else
                return "G";




        }

        public async Task<string> Leopard(GeneDefinition gene)
        {
            var roll = _rnd.NextDouble();

            if (roll < 0.962)
                return "lp";

            else
                return "LP";

        }

        public async Task<string> Default(GeneDefinition gene)
        {


            List<string> alleles = [.. gene.Alleles];

            int index = _rnd.Next(alleles.Count);

            return alleles[index];


        }


    }
}
