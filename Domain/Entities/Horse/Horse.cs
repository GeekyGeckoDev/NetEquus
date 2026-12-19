using Domain.Entities.Breeds;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.Horse
{
    public class Horse
    {
        [Key]
        public Guid HorseId { get; set; }

        public string Name { get; set; }

        public Guid BreedId { get; set; }
        public string Sex { get; set; }

        public DateOnly BirthDate { get; set; }
        public GeneCollection GeneCollection { get; set; }

        public Guid AppearanceId { get; set; }

        public virtual HorseAppearance HorseAppearance { get; set; }

        public virtual Breed Breed { get; set; }

        public int Height { get; set; }
    }
}
