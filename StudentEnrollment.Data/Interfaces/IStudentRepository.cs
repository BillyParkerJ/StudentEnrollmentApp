using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollment.Data.Interfaces
{
    public interface IStudentRepository: IGenericrepository<Student>
    {
        Task<Student> GetStudentDetails(int studentID);
    }
}
