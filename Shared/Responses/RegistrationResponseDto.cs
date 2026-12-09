using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Responses
{
    public class RegistrationResponseDto
    {
        public bool IsAllowed { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? UserId { get; set; }
    }
}
