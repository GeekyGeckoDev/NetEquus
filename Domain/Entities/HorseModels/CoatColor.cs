using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities.HorseModels
{
    public class CoatColor
    {
        [Key]
        public Guid ColorId { get; set; }

        public Guid ModelId { get; set; }
        public string Color { get; set; }

        public string Image { get; set; } = string.Empty;
    }
}
