
using Microsoft.EntityFrameworkCore;
using StudentEnrollment.Data.Interfaces;

namespace StudentEnrollment.Data.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(StudentEnrollment_DBContext dBContext): base(dBContext) 
        {            
        }

        public async Task<Course> GetStudentList(int courseID)
        {
            var studentList = await _dBContext.Courses
                .Include(q => q.Enrollments)
                .ThenInclude(q => q.Student)
                .FirstOrDefaultAsync(q => q.ID == courseID);
            return studentList;
        }
    }
}
