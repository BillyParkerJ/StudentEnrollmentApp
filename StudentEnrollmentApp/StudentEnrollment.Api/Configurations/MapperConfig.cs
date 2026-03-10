using AutoMapper;
using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Api.DTO.Student;
using StudentEnrollment.Data;

namespace StudentEnrollment.Api.Configurations
{
    public class MapperConfig: Profile
    {
        public MapperConfig()
        {
            CreateMap<Course, Course_DTO>().ReverseMap();
            CreateMap<Course, CreateCourse_DTO>().ReverseMap();
            CreateMap<Course, CourseDetails_DTO>()
                .ForMember(q => q.Students, x => x.MapFrom(course => course.Enrollments.Select(stu => stu.Student)))
                .ReverseMap();

            CreateMap<Student, CreateStudent_DTO>().ReverseMap();
            CreateMap<Student, Student_DTO>().ReverseMap();
            CreateMap<Course, CreateCourse_DTO>().ReverseMap();
            CreateMap<Student, StudentDetails_DTO>()
                .ForMember(q => q.Courses, x => x.MapFrom(stu => stu.Enrollments.Select(course => course.Course)))
                .ReverseMap();

            CreateMap<Course, CreateCourse_DTO>().ReverseMap();
            CreateMap<Course, CreateCourse_DTO>().ReverseMap();
        }
    }
}
