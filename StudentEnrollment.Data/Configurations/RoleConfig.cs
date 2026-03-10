using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace StudentEnrollment.Data.Configurations
{
    internal class RoleConfig : IEntityTypeConfiguration<IdentityRole>
    {
        public RoleConfig()
        {

        }
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "29287f8f-5025-494b-8aee-ca419d683ad3",
                    Name = "User",
                    NormalizedName = "USER"
                });
        }
    } 
}
