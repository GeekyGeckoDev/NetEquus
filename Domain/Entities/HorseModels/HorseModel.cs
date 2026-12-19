using Domain.Entities.Breeds;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.HorseModels
{
    public class HorseModel
    {
        [Key]
        public Guid ModelId { get; set; }

        public Guid BreedId { get; set; }

        public virtual Breed Breed { get; set; }

        public string Sex { get; set; }

        public string Maturity { get; set; }

        public ICollection<CoatColor> Coats { get; set; }

        public ICollection<HairColor> HairColors { get; set; } = [];

        public string Lineart { get; set; } = string.Empty;
    }
}
