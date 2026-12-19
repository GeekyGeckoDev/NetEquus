using Application.GeneticsApp.GeneServices;
using Domain.Entities.Horse;
using Shared.Dtos.HorseDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.HorseApp.Genetics.PhenotypeHelpers
{
    public class BaseColor
    {

        private readonly CountAlleles _countAlleles;

        public BaseColor(CountAlleles countAlleles)
        {
            _countAlleles = countAlleles;
        }
        public async Task<PhenoTypeDto> DetermineBaseColor (GeneCollection genes, PhenoTypeDto pheno)
        {
            var extension = genes.Genotypes.FirstOrDefault(gt => gt.Name == "Extension");
            var agouti = genes.Genotypes.FirstOrDefault(gt => gt.Name == "Agouti");


            if (extension is { Allele1: "e", Allele2: "e" })
            {
                pheno.BaseColor = "Chestnut";
                pheno.PhenoType = "Chestnut";
            }

            var hasAAllele = await _countAlleles.CountAllelesAsync(agouti, "A");

            if (hasAAllele.instances != 0 )
            {
                pheno.BaseColor = "Bay";
                pheno.PhenoType = "Bay";

            }

            else
            {

                pheno.BaseColor = "Black";
                pheno.PhenoType = "Black";
            }

            return pheno;
        }

    }
}
