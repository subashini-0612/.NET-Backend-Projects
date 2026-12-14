using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BusBooking
{
    public class JwtService
    {
        private readonly string _SECRETkEY = "MySuperSecretKey1234567890!@#%^Z_Extra_1234567890";
        public string GenerateToken(string username)
        {
            var claim = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,username),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_SECRETkEY));
            var cred = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: "https://localhost:7240",
                audience: "https://localhost:7240",
                claims: claim,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: cred);
            
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
