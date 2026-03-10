using StudentEnrollment.Data.Interfaces;

namespace StudentEnrollment.Data.Repositories
{
    public class EnrollmentRepository :GenericRepository<Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(StudentEnrollment_DBContext dbCont) : base(dbCont)
        {
        }
    }
}
