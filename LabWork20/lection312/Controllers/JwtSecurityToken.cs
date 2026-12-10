using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace lection312.Controllers
{
    internal class JwtSecurityToken
    {
        private SigningCredentials credentials;
        private List<Claim> claims;
        private DateTime expires;

        public JwtSecurityToken(SigningCredentials credentials, List<Claim> claims, DateTime expires)
        {
            this.credentials = credentials;
            this.claims = claims;
            this.expires = expires;
        }

        public JwtSecurityToken(SigningCredentials credentials, List<Claim> claims, SigningCredentials signingCredentials, DateTime expires)
        {
            this.credentials = credentials;
            this.claims = claims;
        }
    }
}