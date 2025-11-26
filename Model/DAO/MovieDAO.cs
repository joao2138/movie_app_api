using Dapper;
using MovieAPI.Data;

namespace MovieAPI.Model.DAO
{
   public class MovieDAO(AppDbProvider appDb)
   {
      private readonly AppDbProvider _appDb = appDb;



      public async Task<List<MovieModel>> Search(
         string query,
         string userId,
         int limit = 10,
         int skip = 0,
         CancellationToken ct = default)
      {
         using var conn = _appDb.NewConnection();

         const string sql =
         $"""
          SELECT 
             movie_id {nameof(MovieModel.MovieId)}, 
             movie_name {nameof(MovieModel.MovieName)}, 
             cover_path {nameof(MovieModel.CoverUrl)}, 
             description {nameof(MovieModel.Description)}, 
             genres {nameof(MovieModel.Genres)}, 
             released_at {nameof(MovieModel.ReleasedAt)},
             IIF(fk_movie_id IS NULL, 0, 1) AS {nameof(MovieModel.Favorited)}
        
          FROM movies
          LEFT JOIN favorites 
            ON movie_id = favorites.fk_movie_id AND fk_user_id = @userId
                 
          WHERE movie_name LIKE concat('%', @query, '%')
          LIMIT @limit OFFSET @skip
         """;

         ct.ThrowIfCancellationRequested();

         var param = new { query, limit, skip, userId };

         var movies = await conn.QueryAsync<MovieModel>(sql, param).ConfigureAwait(false);

         return movies.ToList();
      }



      public async Task<MovieModel?> GetMovieById(string id, string userId)
      {
         using var conn = _appDb.NewConnection();

         const string sql =
         $"""
         SELECT 
             movie_id {nameof(MovieModel.MovieId)}, 
             movie_name {nameof(MovieModel.MovieName)}, 
             cover_path {nameof(MovieModel.CoverUrl)}, 
             description {nameof(MovieModel.Description)}, 
             genres {nameof(MovieModel.Genres)}, 
             released_at {nameof(MovieModel.ReleasedAt)},
             IIF(fk_movie_id IS NULL, 0, 1) AS {nameof(MovieModel.Favorited)}
         
         FROM movies
         LEFT JOIN favorites ON movie_id = favorites.fk_movie_id AND
            fk_user_id = @userId

         WHERE movie_id = @id
         """;

         var param = new { id, userId };

         return await conn.QueryFirstOrDefaultAsync<MovieModel>(sql, param).ConfigureAwait(false);
      }



      public async Task<List<MovieModel>> Destaques(string userId)
      {
         using var conn = _appDb.NewConnection();

         const string sql =
         $"""
         SELECT 
             movie_id {nameof(MovieModel.MovieId)}, 
             movie_name {nameof(MovieModel.MovieName)}, 
             cover_path {nameof(MovieModel.CoverUrl)}, 
             description {nameof(MovieModel.Description)}, 
             genres {nameof(MovieModel.Genres)}, 
             released_at {nameof(MovieModel.ReleasedAt)},
             IIF(fk_movie_id IS NULL, 0, 1) AS {nameof(MovieModel.Favorited)}
         
         FROM movies
         LEFT JOIN favorites ON movie_id = favorites.fk_movie_id AND fk_user_id = @userId
         --  LIMIT 6;
         """;

         var movies = await conn.QueryAsync<MovieModel>(sql, new { userId })
                                .ConfigureAwait(false);

         return movies.ToList();
      }


      public async Task<List<MovieModel>> GetFavorites(string userId, int limit, int skip, CancellationToken ct = default)
      {
         using var conn = _appDb.NewConnection();

         const string sql =
         $"""
         SELECT 
             movie_id {nameof(MovieModel.MovieId)}, 
             movie_name {nameof(MovieModel.MovieName)}, 
             cover_path {nameof(MovieModel.CoverUrl)}, 
             description {nameof(MovieModel.Description)}, 
             genres {nameof(MovieModel.Genres)}, 
             released_at {nameof(MovieModel.ReleasedAt)},
             IIF(fk_movie_id IS NULL, 0, 1) AS {nameof(MovieModel.Favorited)}
         
         FROM movies
         JOIN favorites ON movie_id = favorites.fk_movie_id

         WHERE fk_user_id = @userId
         ORDER BY added_at DESC
         LIMIT @limit OFFSET @skip;
         """;

         ct.ThrowIfCancellationRequested();

         var param = new { limit, skip, userId };

         var favorites = await conn.QueryAsync<MovieModel>(sql, param).ConfigureAwait(false);

         return favorites.ToList();
      }



      public async Task<FavoritesStatus> AddOrRemove(string userId, string movieId)
      {
         using var conn = _appDb.NewConnection();

         const string selectMovie =
         """
            SELECT fk_movie_id FROM favorites
            WHERE fk_user_id = @userId and fk_movie_id = @movieId
         """;

         const string addFavorite =
         """
            INSERT INTO favorites (fk_user_id, fk_movie_id)
            SELECT @userId, @movieId
            WHERE EXISTS (
                  SELECT 1 FROM movies
                  WHERE movie_id = @movieId
            );
         """;

         var param = new { userId, movieId };

         var movieIdFromDb = await conn.QueryFirstOrDefaultAsync<string>(selectMovie, param)
                                       .ConfigureAwait(false);


         if (movieIdFromDb is null)
         {
            var addedRows = await conn.ExecuteAsync(addFavorite, param);
            return addedRows > 0 ? FavoritesStatus.added : FavoritesStatus.error;
         }

         var deletedRows = await conn.ExecuteAsync(
            """
               DELETE FROM favorites 
               WHERE fk_user_id = @userId AND fk_movie_id = @movieId
            """,
            param
           )
           .ConfigureAwait(false);


         return deletedRows > 0 ? FavoritesStatus.removed : FavoritesStatus.error;
      }
   }
}
