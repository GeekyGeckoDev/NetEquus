using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.Genetics
{
    public class GeneDefinition
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string FullName { get; set; }

        public string Locus { get; set; }

        public List<String> Alleles { get; set; } = [];

        public Dictionary<string, int> DominanceOrder { get; set; }

        public string InheritancePattern { get; set; }

        public string Description { get; set; }

        public string Effects { get; set; }

        public GeneDefinition(string name, string fullName, string locus, List<string> alleles, Dictionary<string, int> dominanceOrder, string inheritancePattern, string description, string effects)
        {
            Id = new Guid();
            Name = name;
            FullName = fullName;
            Locus = locus;
            Alleles = alleles;
            DominanceOrder = dominanceOrder;
            InheritancePattern = inheritancePattern;
            Description = description;
            Effects = effects;
        }

        public GeneDefinition() { }
    }
}
