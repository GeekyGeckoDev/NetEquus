using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GenerateAlleleRoan(Random? rnd = null)
    {
        private readonly Random _rnd = rnd;

        public async Task<string> RandomRoanAsync(GeneDefinition gene)
        {
            var roll = _rnd.NextDouble();

            if (roll < 0.95)
                return "rn";

            else
            {
                var rollAgain = _rnd.NextDouble();
                if (rollAgain < 0.89)
                    return "RN1";
                else
                    return "RN2";

            }
        }

        public async Task<(string allele1, string allele2)> RandomRoanMarkerAsync(List<string> alleles)
        {
            string allele1;
            string allele2;

            bool hasRn = alleles.Contains("rn");
            bool hasRoan = alleles.Contains("RN1") || alleles.Contains("RN2");

            if (hasRn)
            {
                allele2 = "n";

                if (hasRoan)
                {
                    allele1 = _rnd.NextDouble() < 0.84 ? "RnM" : "n";
                }
                else
                {
                    allele1 = "n";
                }
            }
            else if (hasRoan)
            {
                var roll = _rnd.NextDouble();

                if (roll < 0.84)
                {
                    allele1 = "RnM";
                    allele2 = "RnM";
                }
                else
                {
                    allele1 = "n";
                    allele2 = "n";
                }
            }
            else
            {
                allele1 = "n";
                allele2 = "n";
            }

            return (allele1, allele2);
        }
    }
}
