namespace StudentEnrollment.Data.Interfaces
{
    public interface ICourseRepository : IGenericrepository<Course>
    {
        Task<Course> GetStudentList(int courseID);
    }
}
