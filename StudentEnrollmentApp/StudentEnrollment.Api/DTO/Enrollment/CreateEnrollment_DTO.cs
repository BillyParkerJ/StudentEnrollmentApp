using FluentValidation;
using StudentEnrollment.Data.Interfaces;
using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Api.DTO.Student;
using StudentEnrollment.Data.Repositories;

namespace StudentEnrollment.Api.DTO.Enrollment
{
    public class CreateEnrollment_DTO
    {
        public int CourseID { get; set; }
        public int StudentID { get; set; }
    }

    public class Create_Enrollment_DTO_Validator : AbstractValidator<CreateEnrollment_DTO>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IStudentRepository _studentRepository;
    
        public Create_Enrollment_DTO_Validator(ICourseRepository courseRepository, IStudentRepository studentRepository)
        {
            this._courseRepository = courseRepository;
            this._studentRepository = studentRepository;

            RuleFor(x => x.CourseID)
                .MustAsync(async (id, token) =>
                {
                    var courseExists = await _courseRepository.ExistsEntity(id);
                    return courseExists;
                })
                .WithMessage("CourseID does not exist");

            RuleFor(x => x.StudentID)
                .MustAsync(async (id, token) =>
                {
                    var studentExists = await _studentRepository.ExistsEntity(id);
                    return studentExists;
                })
                .WithMessage("StudentID does not exist");
        }
    }
}
