using Microsoft.AspNetCore.Identity;
using StudentEnrollment.Api.DTO.Authentication;

namespace StudentEnrollment.Api.Services
{
    public interface IAuthManager
    {
        Task<AuthResponse_DTO> Login(Login_DTO loginData);
        Task<IEnumerable<IdentityError>> Register(Register_DTO register_DTO);
    }
}
