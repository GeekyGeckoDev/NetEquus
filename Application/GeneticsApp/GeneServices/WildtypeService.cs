using Domain.Entities.Genetics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.GeneticsApp.GeneServices
{
    public class WildtypeService
    {
        public static string GetWildtypeAllele(GeneDefinition gene)
        {
            var wildtypeMap = new Dictionary<string, string>
            {
                ["extension"] = "e",
                ["agouti"] = "a",
                ["dilution"] = "N",
                ["dun"] = "nd2",
                ["kit"] = "n",
                ["frame"] = "n",
                ["splash"] = "n",
                ["leopard"] = "lp",
                ["gray"] = "g",
                ["champagne"] = "n",
                ["flaxen"] = "f",
                ["sooty"] = "sty"
            };

            return wildtypeMap.TryGetValue(gene.Name, out var wildtype)
                ? wildtype
                : gene.Alleles[0];
        }

    }
}
