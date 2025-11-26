using MovieAPI.Data;

namespace MovieAPI.Model.Errors
{
   public class MovieNotFound(string message = "filme não encontrado")

   : AppError(404, message, "movie_not_found");
}
