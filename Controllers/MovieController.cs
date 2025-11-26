using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Data;
using MovieAPI.Data.Extensions;
using MovieAPI.Model;
using MovieAPI.Model.DAO;
using MovieAPI.Model.Errors;

namespace MovieAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   [Authorize]
   public class MovieController(MovieDAO movieDAO) : ControllerBase
   {
      private readonly MovieDAO _movieDAO = movieDAO;


      [HttpGet("search")]
      public async Task<IActionResult> Search(
         string q, 
         CancellationToken ct, 
         byte limit = 10, 
         int skip = 0)
      {
         var userId = User.GetUserId().ToString();

         List<MovieModel> movies = await _movieDAO.Search(q, userId, limit + 1, skip, ct);

         var hasMore = movies.Count > limit;

         if (hasMore) movies.RemoveAt(movies.Count - 1);

         return Ok(new
         {
            itemsReturned = movies.Count,
            skip,
            limit,
            hasMore,
            data = movies.WithFullCoverUrl(HttpContext)
         });
      }



      [HttpGet("destaques")]
      public async Task<IActionResult> Destaques()
      {
         var userId = User.GetUserId().ToString();

         var destaques = await _movieDAO.Destaques(userId);

         destaques.WithFullCoverUrl(HttpContext);

         return Ok(destaques);
      }



      [HttpGet("{id}")]
      public async Task<IActionResult> GetMovieById(string id)
      {
         var userId = User.GetUserId().ToString();

         var movie = await _movieDAO.GetMovieById(id, userId);

         if (movie == null) return new MovieNotFound();

         return Ok(movie.WithFullCoverUrl(HttpContext));
      }


      
      [HttpGet("favorites")]
      public async Task<IActionResult> GetFavorites(CancellationToken ct, byte limit = 10, int skip = 0)
      {
         var userId = User.GetUserId().ToString();

         ct.ThrowIfCancellationRequested();

         var favorites = await _movieDAO.GetFavorites(userId, limit + 1, skip, ct);

         var hasMore = favorites.Count > limit;

         if (hasMore) favorites.RemoveAt(favorites.Count - 1);

         return Ok(new
         {
            itemsReturned = favorites.Count,
            skip,
            limit,
            hasMore,
            data = favorites.WithFullCoverUrl(HttpContext)
         });
      }


     
      [HttpPost("favorites/{movieId}"), HttpGet("favorites/{movieId}")]
      public async Task<IActionResult> AddOrRemoveFavorites(string movieId)
      {
         var userId = User.GetUserId().ToString();

         var result = await _movieDAO.AddOrRemove(userId, movieId);

         if (result == FavoritesStatus.error)
            return new MovieNotFound("não foi possivel adicionar aos favoritos");

         return Ok(new { status = result.ToString() });
      }



   }
}
