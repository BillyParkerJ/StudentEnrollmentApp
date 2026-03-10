using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace StudentEnrollment.Api.DTO.Authentication
{
    public class Register_DTO :Login_DTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    public class Register_DTO_Validator : AbstractValidator<Register_DTO>
    {
        public Register_DTO_Validator() 
        {
            Include(new Login_DTO_Validator());

            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.DateOfBirth)
                .Must((dob) =>
                {
                    if (dob.HasValue)
                    {
                        return dob.Value < DateTime.Now;
                    }
                    return true;
                });
        
        }

    }
}
