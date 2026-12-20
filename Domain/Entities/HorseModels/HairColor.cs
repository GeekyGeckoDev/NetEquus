using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;

namespace Domain.Entities.HorseModels
{
    public class HairColor
    {
        [Key]
        public Guid HairColorId { get; set; }

        public Guid ModelId { get; set; }

        public string Image { get; set; }

        public string Color { get; set; }

        public string Category { get; set; }
    }
}
