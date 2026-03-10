using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Api.DTO.Enrollment;

namespace StudentEnrollment.Api.DTO.Student
{
    public class StudentDetails_DTO : CreateStudent_DTO
    {

        public List<Course_DTO> Courses { get; set; } = new List<Course_DTO>();

    }
}
