using Application.GeneticsApp.IGeneServices;
using Domain.Entities.Breeds;
using Domain.Entities.Genetics;
using Domain.Entities.Horse;
using Shared.Dtos.GeneticDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class GeneRegistryService(GenerateCustomProbabilities customProbabilities, GenerateAllele allele, AlleleProbabilities probabilities, GenerateAlleleRoan roan, IGeneDefinitionsService definitionsService) : IGeneRegistryService
    {
        private readonly GenerateCustomProbabilities _customProbabilities = customProbabilities;

            private readonly GenerateAllele _allele = allele;

            private readonly AlleleProbabilities _probabilities = probabilities;

            private readonly GenerateAlleleRoan _roan = roan;

            private readonly IGeneDefinitionsService _definitionService = definitionsService;

        public async Task<GeneCollection> GenerateGeneCollectionAsync (Breed breed)
        {
            List<GeneDefinition> genes = await _definitionService.GetAllGeneDefinitionsAsync();

            List<GeneBreedDefinitionDto> genebreeds = new();

            foreach(var genedef in genes)
            {
                var genebreed = new GeneBreedDefinitionDto
                {
                    Gene = genedef
                };

                if (breed.CustomProbabilities != null && breed.CustomProbabilities.ContainsKey(genedef.Name))
                {
                    float probability = breed.CustomProbabilities[genedef.Name];

                    genebreed.CustomProbability = probability;
                }

                if (breed.ExcludedGenes?.Contains(genedef.Name) == true)
                {
                    genebreed.Excluded = true;
                }

                genebreeds.Add(genebreed);
            }

            var geneCollection = new GeneCollection();

            foreach(var gene in genebreeds)
            {
                var (allele1, allele2) = await GenerateRandomAllelePair(gene);
                geneCollection.Genotypes.Add(new Genotype {Name = gene.Gene.Name, Allele1 = allele1, Allele2 = allele2});

            }

            var roanGenotype = geneCollection.Genotypes
            .FirstOrDefault(gt => gt.Name == "Roan");

            if (roanGenotype != null)
            {
                List<string> alleles = new List<string>
            {
                roanGenotype.Allele1,
                roanGenotype.Allele2
            };

                var (allele1, allele2) = await _roan.RandomRoanMarkerAsync(alleles);

                roanGenotype.Allele1 = allele1;
                roanGenotype.Allele2 = allele2;
                roanGenotype.Name = "RoanMarker";

                
            }

            return geneCollection;

        }

        public async Task<(string allele1, string allele2)> GenerateRandomAllelePair(GeneBreedDefinitionDto gene)
        {
            string allele1;
            string allele2;

            if (gene.Excluded)
            {
                allele1 = WildtypeService.GetWildtypeAllele(gene.Gene);
                allele2 = WildtypeService.GetWildtypeAllele(gene.Gene);

            }

            else if (gene.CustomProbability != null)
            {
                allele1 = await _customProbabilities.GenerateWithCustomProbability(gene.Gene, (float)gene.CustomProbability);
                allele2 = await _customProbabilities.GenerateWithCustomProbability(gene.Gene, (float)gene.CustomProbability);

            }

            else
            {
                switch (gene.Gene.Name)
                {
                    case "Kit":
                        {
                            allele1 = await _allele.RandomKitAlleleAsync(gene.Gene);
                            allele2 = await _allele.RandomKitAlleleAsync(gene.Gene);
                            break;

                        }

                    case "Splash":
                        {
                            allele1 = await _probabilities.Splash(gene.Gene);
                            allele2 = await _probabilities.Splash(gene.Gene);
                            break;
                        }

                    case "Champagne":
                        {
                            allele1 = await _probabilities.Champagne(gene.Gene);
                            allele2 = await _probabilities.Champagne(gene.Gene);
                            break;
                        }


                    case "Grey":
                        {
                            allele1 = await _probabilities.Grey(gene.Gene);
                            allele2 = await _probabilities.Grey(gene.Gene);
                            break;
                        }

                    case "Roan":
                        {
                            allele1 = await _roan.RandomRoanAsync(gene.Gene);
                            allele2 = await _roan.RandomRoanAsync(gene.Gene);
                            break;
                        }

                    case "Leopard":
                        {
                            allele1 = await _probabilities.Leopard(gene.Gene);
                            allele2 = await _probabilities.Leopard(gene.Gene);
                            break;
                        }
                }

                allele1 = await _probabilities.Default(gene.Gene);
                allele2 = await _probabilities.Default(gene.Gene);

            }

            return (allele1, allele2);



        }

    }
}
