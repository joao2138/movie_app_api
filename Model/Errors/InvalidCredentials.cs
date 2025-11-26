using MovieAPI.Data;

namespace MovieAPI.Model.Errors
{
   public class InvalidCredentials() : 
   AppError(401, "Usuário ou senha incorreto","invalid_credentials");
   
   
}
