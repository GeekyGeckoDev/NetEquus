using Shared.Dtos.Foaling;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class ProbabilitiesBreeding
    {
        public async Task<List<FoalCombinations>> GetOffSpringCombinations(ParentsAlleles parents)
        {
            var outcomes = new List<FoalCombinations>();

            foreach (var allele1 in parents.Dam)
            {
                foreach (var allele2 in parents.Sire)
                {
                    var foal = new FoalCombinations
                    {
                        Allele1 = allele1,
                        Allele2 = allele2,
                        Percentage = 0.25
                    };

                    outcomes.Add(foal);

                }

            }

            var dupli = RemoveDuplications(outcomes);

            return dupli;

        }

        public static List<FoalCombinations> RemoveDuplications(List<FoalCombinations> foals)
        {
            List<FoalCombinations> results = new();

            for (int i = 0; i < foals.Count; i++)
            {
                var existing = results.FirstOrDefault(f =>
                    (f.Allele1 == foals[i].Allele1 && f.Allele2 == foals[i].Allele2) ||
                    (f.Allele1 == foals[i].Allele2 && f.Allele2 == foals[i].Allele1));

                if (existing != null)
                {
                    existing.Percentage += foals[i].Percentage;
                }
                else
                {
                    results.Add(foals[i]);
                }
            }

            return results;
        }
    }
    }
