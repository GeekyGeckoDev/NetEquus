using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.Horse
{
    public class Genotype
    {

        [Required]
        public string Name { get; set; }
        [Required]
        public string Allele1 { get; set; }
        [Required]
        public string Allele2 { get; set; }
    }
}
