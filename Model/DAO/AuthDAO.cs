using Dapper;
using Microsoft.Data.Sqlite;
using MovieAPI.Data;
using MovieAPI.Model.Errors;
using MovieAPI.Model.request;
using MovieAPI.Services;
using OneOf;

namespace MovieAPI.Model.DAO
{
   public class AuthDAO(AppDbProvider db, RefreshTokenService refresh)
   {
      private readonly AppDbProvider _db = db;
      private readonly RefreshTokenService _refresh = refresh;


      public async Task<OneOf<UserModel, AppError>> Login(LoginRequest userRequest)
      {
         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         var isEmail = Email.IsEmail(userRequest.UserName);

         var column = isEmail ? "email" : "user_name";

         var sql =
         $"""
         SELECT id, password_hash
         FROM users
         WHERE {column} = @UserNameNormalized
         """;


         var (id, passwordHash) =
            await conn.QueryFirstOrDefaultAsync<(string?, string?)>(sql, userRequest)
                      .ConfigureAwait(false);


         if (id is not null && PasswordHash.Compare(passwordHash!, userRequest.Password))
         {
            var user = await GetUserById(id, conn).ConfigureAwait(false);

            if (user is not null) return user;

         }

         return new InvalidCredentials();
      }



      public Task<UserModel?> GetUserById(string userId, SqliteConnection conn)
      {
         const string sql =
         $"""
         SELECT
            id {nameof(UserModel.Id)},
            user_name {nameof(UserModel.UserName)},
            email {nameof(UserModel.Email)},
            created_at {nameof(UserModel.CreatedAt)},
            user_type {nameof(UserModel.UserType)}
         
         FROM users
         WHERE id = @userId
         """;

         return conn.QuerySingleOrDefaultAsync<UserModel>(sql, new { userId });
      }



      public async Task<UserModel?> ValidateRefreshToken(string userId, RefreshTokenRequest request)
      {
         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         var isValid = await _refresh.ValidateRefreshToken(conn, userId, request.RefreshToken)
                                     .ConfigureAwait(false);


         if (isValid) return await GetUserById(userId, conn).ConfigureAwait(false);

         return null;
      }











      //private async Task UpdateHash(string userId, string newHash, SqliteConnection conn)
      //{
      //   const string sql =
      //   """
      //   UPDATE users 
      //   SET password_hash = @newHash
      //   WHERE id = @userId
      //   """;

      //   var transaction = await conn.BeginTransactionAsync();

      //   var rows = await conn.ExecuteAsync(sql, new { newHash, userId }, transaction);
      //}




   }
}
