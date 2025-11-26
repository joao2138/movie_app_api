using MovieAPI.Model;

namespace MovieAPI.Data.Extensions
{
   public static class MovieExtensions
   {
      public static IEnumerable<MovieModel> WithFullCoverUrl(this IEnumerable<MovieModel> movies, HttpContext context)
      {
         var hostScheme = context.Request.GetHostScheme();

         foreach (var movie in movies)
         {
            if (!string.IsNullOrEmpty(movie.CoverUrl))
               movie.CoverUrl = string.Join('/', hostScheme, movie.CoverUrl.TrimStart('/'));
         }

         return movies;
      }



      public static MovieModel WithFullCoverUrl(this MovieModel movie, HttpContext context)
      {
         var hostScheme = context.Request.GetHostScheme();

         if (!string.IsNullOrEmpty(movie.CoverUrl))
            movie.CoverUrl = string.Join('/', hostScheme, movie.CoverUrl.TrimStart('/'));


         return movie;
      }
   }
}
