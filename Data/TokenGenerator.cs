using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MovieAPI.Model;

namespace MovieAPI.Data
{
   public class TokenGenerator(IConfiguration configuration)
   {
      private byte[] Key => Encoding.ASCII.GetBytes(configuration["Jwt:Key"]!);



      public string CreateToken(UserModel user)
      {
         List<Claim> claimsDefault =
         [
              new("userId", user.Id),
              new(ClaimTypes.Role, user.UserType),
         ];

         return Create(claimsDefault);
      }


      public string CreateRefreshToken()
      {
         var randomNumber = RandomNumberGenerator.GetBytes(36);
         return Convert.ToBase64String(randomNumber);
      }




      private string Create(IEnumerable<Claim> claims)
      {
         int exp = int.Parse(configuration["Jwt:TokenExpMinutes"]!);

         var tokenConfig = new SecurityTokenDescriptor
         {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(exp),
            NotBefore = DateTime.UtcNow,

            SigningCredentials =
               new SigningCredentials(new SymmetricSecurityKey(Key), SecurityAlgorithms.HmacSha256Signature),

         };

         var tokenHandler = new JwtSecurityTokenHandler();
         var token = tokenHandler.CreateToken(tokenConfig);

         return tokenHandler.WriteToken(token);
      }



   }
}
