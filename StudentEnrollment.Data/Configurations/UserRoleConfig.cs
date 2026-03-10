using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentEnrollment.Data.Configurations
{
    internal class UserRoleConfig : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public UserRoleConfig()
        {

        }
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3",
                    UserId = "408aa845-3d84-4421-8342-7269ec64d949",
                },
                new IdentityUserRole<string>
                {
                    RoleId = "29287f8f-5025-494b-8aee-ca419d683ad3",
                    UserId = "3f4631bd-f907-44ß9-b416-ba356312e659",
                });
        }
    } 
}
