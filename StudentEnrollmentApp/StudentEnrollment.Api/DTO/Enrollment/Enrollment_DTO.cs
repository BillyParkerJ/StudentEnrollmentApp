using FluentValidation;
using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Api.DTO.Student;
using StudentEnrollment.Data.Interfaces;

namespace StudentEnrollment.Api.DTO.Enrollment
{
    public class Enrollment_DTO : CreateEnrollment_DTO
    {
        public int CourseID { get; set; }
        public int StudentID { get; set; }

        public virtual Course_DTO Course { get; set; }
        public virtual Student_DTO Student { get; set; }
    }

    public class Enrollment_DTO_Validator : AbstractValidator<Enrollment_DTO>
    {
        public Enrollment_DTO_Validator(ICourseRepository courseRepository, IStudentRepository studentRepository)
        {
            Include(new Create_Enrollment_DTO_Validator(courseRepository, studentRepository));
        }

    }
}
