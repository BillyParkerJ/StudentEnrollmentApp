using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace StudentEnrollment.Api.DTO.Authentication
{
    public class Login_DTO
    {
        public string EmailAdress { get; set; }
        public string Password { get; set; }
    }

    public class Login_DTO_Validator: AbstractValidator<Login_DTO>
    {
        public Login_DTO_Validator() 
        { 
            RuleFor(x => x.EmailAdress)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Invalid E-Mail Adress!");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MaximumLength(50)
                .MinimumLength(5);
        }
    }
}
