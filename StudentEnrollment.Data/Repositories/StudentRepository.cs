using Microsoft.EntityFrameworkCore;
using StudentEnrollment.Data.Interfaces;

namespace StudentEnrollment.Data.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(StudentEnrollment_DBContext dBContext) : base(dBContext)
        {
        }

        public async Task<Student> GetStudentDetails(int studentID)
        {
            var student = await _dBContext.Students
                .Include(q => q.Enrollments).ThenInclude(q => q.Course)
                .FirstOrDefaultAsync(q => q.ID == studentID);

            return student;
        }
    }
}
