using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MovieAPI.Model.request
{
   public class LoginRequest
   {
      [Required(ErrorMessage = "O nome de usuario é obrigatorio")]
      public required string UserName { get; init; }


      [JsonIgnore]
      public string UserNameNormalized => UserName.Normalize();


      [Required(ErrorMessage = "A senha é obrigatoria")]
      public required string Password { get; init; }


      public bool RememberMe { get; init; } = true;
   }
}
