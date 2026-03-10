using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using StudentEnrollment.Api.DTO.Authentication;
using StudentEnrollment.Api.EndPoints;
using StudentEnrollment.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentEnrollment.Api.Services
{
    public class AuthManager : IAuthManager
    {
        private readonly UserManager<SchoolUser> _userManager;
        private readonly IConfiguration _config;
        private SchoolUser? _user;
        public AuthManager(UserManager<SchoolUser> userManager, IConfiguration config) 
        { 
          this._userManager = userManager;
          this._config = config;
        }

        public async Task<AuthResponse_DTO> Login(Login_DTO loginData)
        {
            _user = await _userManager.FindByEmailAsync(loginData.EmailAdress);
            if (_user == null)
            {
                return default;
            }

            bool isValidCredentials = await _userManager.CheckPasswordAsync(_user, loginData.Password);
            if (!isValidCredentials)
            {
                return default;
            }

            var token = await GenerateTokenAsync();

            return new AuthResponse_DTO
            {
                Token = token,
                UserID = _user.Id,
            };
        }

        public async Task<IEnumerable<IdentityError>> Register(Register_DTO register_DTO)
        {
            _user = new SchoolUser
            {
                DateOfBirth = register_DTO.DateOfBirth,
                Email = register_DTO.EmailAdress,
                UserName = register_DTO.EmailAdress,
                FirstName = register_DTO.FirstName,
                LastName = register_DTO.LastName

            };

            var result = await _userManager.CreateAsync(_user, register_DTO.Password);
            if(result.Succeeded)
            {
                await _userManager.AddToRoleAsync(_user, "User");
            }

            return result.Errors;
        }

        private async Task<string> GenerateTokenAsync()
        {
            var secKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWTSettings:Key"]));
            var credentials = new SigningCredentials(secKey, SecurityAlgorithms.Aes128CbcHmacSha256);

            var roles = await _userManager.GetRolesAsync(_user);
            var roleClaims = roles.Select(x => new Claim(ClaimTypes.Role, x)).ToList();
            var userClaims = await _userManager.GetClaimsAsync(_user);

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, _user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("userID", _user.Id)
            }.Union(userClaims).Union(roleClaims);

            var token = new JwtSecurityToken(
                issuer: _config["JWTSettings:Issuer"],
                audience: _config["JWTSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(Convert.ToInt32(_config["JWTSetting:Duration"]))
                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
