using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollment.Data.Configurations
{
    internal class CourseConfig: IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasData(
                new Course
                {
                    ID = 1,
                    Title = "API_minimal_DEV",
                    Name = "Test_1",
                    Credits = 3,
                },
                new Course
                {
                    ID = 2,
                    Title = "API_minimal_DEV_2",
                    Name = "Test_2",
                    Credits = 5,
                });
        }        

        
    }
}
