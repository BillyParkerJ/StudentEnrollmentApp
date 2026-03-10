using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentEnrollment.Data.Configurations
{
    internal class SchoolUserConfig : IEntityTypeConfiguration<SchoolUser>
    {
        public SchoolUserConfig()
        {

        }
        public void Configure(EntityTypeBuilder<SchoolUser> builder)
        {
            var hasher = new PasswordHasher<SchoolUser>();

            builder.HasData(
                new SchoolUser
                {
                    Id = "408aa845-3d84-4421-8342-7269ec64d949",
                    Email = "schooladmin@localhost.com",
                    NormalizedEmail = "SCHOOLADMIN@LOCALHOST.COM",
                    UserName = "schooladmin",
                    FirstName = "School",
                    LastName = "Admin",
                    PasswordHash = hasher.HashPassword(null, "P@ssword_1"),
                    EmailConfirmed = true,
                },
                new SchoolUser
                {
                    Id = "3f4631bd-f907-44ß9-b416-ba356312e659",
                    Email = "schooluser@localhost.com",
                    NormalizedEmail = "SCHOOLUSER@LOCALHOST.COM",
                    UserName = "schooluser",
                    FirstName = "School",
                    LastName = "User",
                    PasswordHash = hasher.HashPassword(null, "P@ssword_2"),
                    EmailConfirmed = true,
                });
        }
    } 
}
