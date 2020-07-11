using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using com.Shared.Core.Consts;
using Microsoft.Extensions.Logging;

namespace com.Shared.Core
{
    public class TokenExtractor
    {
        public List<Claim> Claims { get; set; }
        public string Issure { get; set; }
        public string SubjectId { get; set; }
        public string CustomerName { get; set; }
        public bool TokenExtracted { get; set; } = false;
        public TokenExtractor(string token)
        {
            if (string.IsNullOrEmpty(token))
                return;
            try
            {
                Claims = new List<Claim>();
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token.Substring(7, token.Length - 7));
                Claims = jwtToken.Claims.ToList();
                Issure = jwtToken.Issuer;
                SubjectId = jwtToken.Subject;
                TokenExtracted = true;
            }
            catch (Exception)
            {
                this.Log().LogWarning("an error happened during extracting the token fields");
            }
        }
    }

}
