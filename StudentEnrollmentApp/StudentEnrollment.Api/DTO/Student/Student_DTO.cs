using FluentValidation;

namespace StudentEnrollment.Api.DTO.Student
{
    public class Student_DTO : CreateStudent_DTO
    {
        public int ID { get; set; }
    }

    public class Student_DTO_Validator : AbstractValidator<Student_DTO>
    {
        public Student_DTO_Validator()
        {
            Include(new Create_Student_DTO_Validator());
        }
    }
}
