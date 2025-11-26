using System.ComponentModel.DataAnnotations;

namespace MovieAPI.Model.request
{
   public class RegisterRequest
   {
      [Required(ErrorMessage = "O nome de usuario é obrigatorio")]
      [MinLength(4, ErrorMessage = "O nome de usuario deve ter pelo menos 4 caracteres")]
      [MaxLength(80, ErrorMessage = "O nome de usuario deve ter no máximo 80 caracteres")]
      [RegularExpression(@"^[^@]*$", ErrorMessage = "O Nome de Usuário não pode conter o caractere '@'")]
      public required string UserName { get; init; }


      [EmailAddress(ErrorMessage = "Este não é um email valido")]
      [MaxLength(80, ErrorMessage = "O email deve ter no máximo 80 caracteres")]
      public string? Email { get; init; }


      [MinLength(8, ErrorMessage = "A senha deve conter no mínimo 8 caracteres")]
      [MaxLength(64, ErrorMessage = "A senha deve conter no máximo 64 caracteres")]
      public required string Password { get; init; }


      public bool RememberMe { get; init; } = true;


   }
}
