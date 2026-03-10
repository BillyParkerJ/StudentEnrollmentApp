using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using StudentEnrollment.Data.Configurations;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace StudentEnrollment.Data
{
    public class StudentEnrollment_DBContext: IdentityDbContext<SchoolUser>
    {
        public StudentEnrollment_DBContext(DbContextOptions<StudentEnrollment_DBContext> options ) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new CourseConfig());
            builder.ApplyConfiguration(new RoleConfig());
            builder.ApplyConfiguration(new SchoolUserConfig());
            builder.ApplyConfiguration(new UserRoleConfig());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder
                .ConfigureWarnings(warnings => warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

    }
    public class StudentEnrollment_DBContext_Factory : IDesignTimeDbContextFactory<StudentEnrollment_DBContext>
    {
        public StudentEnrollment_DBContext CreateDbContext(string[] args)
        {
            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional:false, reloadOnChange:true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<StudentEnrollment_DBContext>();
            var connectionString = config.GetConnectionString("School_DBConnection");
            optionsBuilder.UseSqlServer(connectionString);
            return new StudentEnrollment_DBContext(optionsBuilder.Options);
        }
    }
}
