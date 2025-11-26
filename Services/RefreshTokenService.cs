using System.Data;
using System.Data.Common;
using Dapper;
using MovieAPI.Data;

namespace MovieAPI.Services
{
   public class RefreshTokenService(AppDbProvider appDbProvider, IConfiguration configuration)
   {
      private readonly AppDbProvider _db = appDbProvider;
      private readonly int Months = int.Parse(configuration["Jwt:RefreshTokenExpMonths"]!);
      private DateTime RefreshExpOnUtc => DateTime.UtcNow.AddMonths(Months);


      public async Task SaveRefreshToken(
            DbConnection conn,
            DbTransaction transaction,
            string userId,
            string refreshtoken,
            DateTime? expires = null)
      {
         const string sql =
           """
            INSERT INTO refresh_tokens (user_id, expires, token)
            VALUES (@userId, @expires, @token)

            ON CONFLICT (user_id)
            DO UPDATE SET
                expires = excluded.expires,
                token = excluded.token;
         """;

         var param = new
         {
            userId = userId.ToString(),
            expires = expires ?? RefreshExpOnUtc,
            token = refreshtoken,
         };

         var rows = await conn.ExecuteAsync(sql, param, transaction);

         if (rows == 0) throw new Exception("Ocorreu um erro ao salvar o refreshToken");
         return;
      }



      public async Task SaveRefreshToken(
         string userId,
         string refreshtoken,
         DateTime? expires = null)
      {
         const string sql =
           """
            INSERT INTO refresh_tokens (user_id, expires, token)
            VALUES (@userId, @expires, @token)

            ON CONFLICT (user_id)
            DO UPDATE SET
                expires = excluded.expires,
                token = excluded.token;
         """;


         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         using var transaction = await conn.BeginTransactionAsync().ConfigureAwait(false);

         var param = new
         {
            userId = userId.ToString(),
            expires = expires ?? RefreshExpOnUtc,
            token = refreshtoken,
         };


         try
         {
            var rows = await conn.ExecuteAsync(sql, param, transaction);

            if (rows == 0) throw new Exception("Ocorreu um erro ao salvar o refreshToken");

            await transaction.CommitAsync().ConfigureAwait(false);
            return;
         }
         catch (Exception)
         {
            await transaction.RollbackAsync();

            throw;
         }

      }



      public async Task RemoveRefreshToken(string userId)
      {
         const string sql =
            """
               DELETE FROM refresh_tokens
               WHERE user_id = @userId
         """;

         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         using var transaction = await conn.BeginTransactionAsync().ConfigureAwait(false);

         try
         {
            await conn.ExecuteAsync(sql, new { userId }, transaction);

            transaction.Commit();
         }
         catch (Exception e)
         {
            transaction.Rollback();

            Console.WriteLine("Exception RemoveRefreshToken:");
            Console.WriteLine(e);
         }
      }



      public async Task<bool> ValidateRefreshToken(
         DbConnection conn,
         string userId,
         string refreshToken)
      {
         const string sql =
         """
            SELECT 1 FROM refresh_tokens
            WHERE user_id = @userId 
            AND token = @refreshToken 
            AND expires > CURRENT_TIMESTAMP;
         """;

         if (conn.State != ConnectionState.Open) await conn.OpenAsync().ConfigureAwait(false);

         var param = new
         {
            userId,
            refreshToken
         };

         var isValid = await conn.QueryFirstOrDefaultAsync<bool>(sql, param)
                                 .ConfigureAwait(false);

         return isValid;
      }
   }
}
