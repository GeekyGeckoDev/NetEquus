using Domain.DomainRules;
using Shared.Dtos.UserDtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.AuthApp.IServices
{
    public interface IEmailValidationService
    {
        Task<RuleResult> CheckEmailAsync(UserRegistrationDto registrationDto);
    }
}
