using System.Security.Claims;

namespace MovieAPI.Data.Extensions
{
   public static class ClaimsPrincipalExtensions
   {
      public static Guid GetUserId(this ClaimsPrincipal user)
      {
         var id = user?.Claims.FirstOrDefault(x => x.Type == "userId")?.Value;

         if (Guid.TryParse(id, out var userId))
         {
            return userId;
         }


         throw new Exception("Não foi possivel obter o Id do usuário");       
      }
   }
}
