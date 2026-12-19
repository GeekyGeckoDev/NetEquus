using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos.Foaling
{
    public class ParentsAlleles
    {
        public List<string> Dam { get; set; }
        public List<string> Sire { get; set; }
    }

    public class FoalCombinations
    {
        public string Allele1 { get; set; }

        public string Allele2 { get; set; }

        public double Percentage { get; set; }
    }

    public class FinalCombination

    {
        public string Allele1 { get; set; }

        public string Allele2 { get; set; }

    }
}
