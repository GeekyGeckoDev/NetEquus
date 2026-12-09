
using Domain.DomainRules;
using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IServices
{
    public interface IValidationManagerService
    {
        Task<RuleResult> FinalValidationAsync(UserRegistrationDto registrationDto);
    }
}
