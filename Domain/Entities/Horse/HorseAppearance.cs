using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.Horse
{
    public class HorseAppearance
    {
        [Key]
        public Guid AppearanceId { get; set; }

        public Guid HorseModelId { get; set; }

        // Generated base appearance
        public string BaseCoat { get; set; }

        public string Lineart { get; set; }

        public List<AppearanceLayer> Layers { get; set; } = [];

        public HairLayer HairLayer { get; set; }

    }
}
