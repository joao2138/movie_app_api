using System.ComponentModel.DataAnnotations;

namespace MovieAPI.Model.request
{
   public class UpdateUserRequest
   {
      [MaxLength(80, ErrorMessage = "O nome de usuario deve ter no máximo 80 caracteres")]
      public string? UserName { get; init; }


      [EmailAddress(ErrorMessage = "Este não é um email valido")]
      [MaxLength(80, ErrorMessage = "O email deve ter no máximo 80 caracteres")]
      public string? Email { get; init; }

   }
}
