using StudentEnrollment.Api.DTO.Student;

namespace StudentEnrollment.Api.DTO.Course
{
    public class CourseDetails_DTO : CreateCourse_DTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Credits { get; set; }

        public List<Student_DTO> Students { get; set; }

    }
}
