using System.ComponentModel.DataAnnotations;

namespace MovieAPI.Model.request
{
   public class RefreshTokenRequest
   {
      [StringLength(49, MinimumLength = 48, ErrorMessage = "refreshtoken ausente")]
      public string RefreshToken { get; set; } = string.Empty;
   }
}
