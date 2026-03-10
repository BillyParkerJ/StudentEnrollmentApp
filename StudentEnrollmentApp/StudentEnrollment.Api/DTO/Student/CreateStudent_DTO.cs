using FluentValidation;

namespace StudentEnrollment.Api.DTO.Student
{
    public class CreateStudent_DTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ID_Number { get; set; }
        public byte[] ProfilePicture { get; set; }
        public string OriginalFileName { get; set; }
    }

    public class Create_Student_DTO_Validator : AbstractValidator<CreateStudent_DTO> 
    {
        public Create_Student_DTO_Validator() 
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.DateOfBirth).NotEmpty();
            RuleFor(x => x.ID_Number).NotEmpty();

            RuleFor(x => x.OriginalFileName)
                .NotNull()
                .When(x => x.ProfilePicture != null);
        }
    }
}
