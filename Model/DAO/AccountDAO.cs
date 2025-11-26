using System.Data;
using System.Data.Common;
using Dapper;
using Microsoft.Data.Sqlite;
using MovieAPI.Data;
using MovieAPI.Model.Errors;
using MovieAPI.Model.request;
using OneOf;

namespace MovieAPI.Model.DAO
{
   public class AccountDAO(AppDbProvider db)
   {
      private readonly AppDbProvider _db = db;

      public async Task<UserModel> CreateUser(
         DbConnection conn,
         DbTransaction transaction,
         RegisterRequest request)
      {

         const string sql =
         $"""
         INSERT INTO users 
            (id, user_name, email, password_hash, user_type, created_at)

         VALUES 
            (@Id, @UserName, @Email, @Password, @UserType, @CreatedAt)
         """;

         var userId = Guid.NewGuid().ToString();

         var param = new
         {
            Id = userId,
            UserName = request.UserName.Normalize(),
            Email = request.Email?.ToLower().Normalize(),
            Password = PasswordHash.Hash(request.Password),
            UserType = "user",
            CreatedAt = DateTime.UtcNow
         };


         var rows = await conn.ExecuteAsync(sql, param, transaction)
                              .ConfigureAwait(false);

         if (rows > 0)
         {
            return new UserModel
            {
               Id = userId,
               UserName = request.UserName,
               Email = request.Email,
               UserType = "user",
               CreatedAt = param.CreatedAt,
            };
         }

         throw new Exception("Ocorreu um erro ao criar conta de usuario");
      }




      public async Task<IEnumerable<UserModel>> GetUsers()
      {
         using var conn = _db.NewConnection();

         await conn.OpenAsync();

         const string sql =
         $"""
         SELECT
            id {nameof(UserModel.Id)},
            user_name {nameof(UserModel.UserName)},
            email {nameof(UserModel.Email)},
            created_at {nameof(UserModel.CreatedAt)},
            user_type {nameof(UserModel.UserType)}
         
         FROM users;
         """;

         return await conn.QueryAsync<UserModel>(sql);
      }



      public async Task<UserModel?> GetUserById(Guid userId)
      {
         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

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

         var param = new { userId = userId.ToString() };

         return await conn.QuerySingleOrDefaultAsync<UserModel>(sql, param)
                          .ConfigureAwait(false);
      }




      public async Task<UserModel?> GetUserById(string userId, SqliteConnection conn)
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

         return await conn.QuerySingleOrDefaultAsync<UserModel>(sql, new { userId });
      }




      public async Task<OneOf<int, AppError>> UpdateUser(string userId, UpdateUserRequest updateUser)
      {
         List<string> updateParts = new(3);

         if (!string.IsNullOrWhiteSpace(updateUser.UserName)) updateParts.Add("user_name = @UserName");
         if (!string.IsNullOrWhiteSpace(updateUser.Email)) updateParts.Add("email = @Email");

         if (updateUser.UserName?.Length < 4) return new AppError(
            400,
            "Erro ao atualizar dados",
            "user_name_too_short",
            ["O nome de usuario deve ter pelo menos 4 caracteres"]
         );

         if (updateParts.Count == 0) return new AppError(
            400,
            "Erro ao atualizar dados",
            "update_user_empty_request",
            ["Pelo menos 1 campo deve ser preenchido"]
         );

         string sql = $"UPDATE users SET {string.Join(',', updateParts)} WHERE id = @userId";

         var param = new
         {
            userId,
            updateUser.UserName,
            updateUser.Email,
         };

         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         using var transaction = await conn.BeginTransactionAsync()
                                           .ConfigureAwait(false);

         try
         {
            int rows = await conn.ExecuteAsync(sql, param, transaction)
                                 .ConfigureAwait(false);

            if (rows > 0)
            {
               transaction.Commit();
               return rows;
            }

            transaction.Rollback();
         }
         catch (SqliteException e) when (e.SqliteErrorCode == 19)
         {
            await transaction.RollbackAsync();

            if (e.Message.Contains("email"))
            {
               return new ConflictResponse("Email não disponivel", "email_not_available");
            }
            else if (e.Message.Contains("user_name"))
            {
               return new ConflictResponse("Nome de usuario não disponivel", "user_name_not_available");
            }

            Console.WriteLine("Erro sqlite UpdateUser\n");
            Console.WriteLine(e);
         }
         catch (Exception e)
         {
            await transaction.RollbackAsync();

            Console.WriteLine("exception UpdateUser:\n");
            Console.WriteLine(e);
         }

         return new InternalErrorResult(["Ocorreu um erro ao atualizar os dados do usuario"]);
      }






      //public async Task<OneOf<int, AppError>> UpdateUserPassword(string userId, UpdateUserPasswordModel passwordModel)
      //{
      //   const string sql =
      //   """
      //   UPDATE users SET 
      //      password_hash = @newHash

      //   WHERE id = @userId;
      //   """;

      //   using var conn = _db.NewConnection();

      //   await conn.OpenAsync();

      //   using var transaction = await conn.BeginTransactionAsync();

      //   try
      //   {
      //      bool passwordIsCorrect =
      //            await ComparePassword(userId, passwordModel.OldPassword, conn, transaction);

      //      if (!passwordIsCorrect)
      //      {
      //         return new AppError(["A antiga senha não confere"]);
      //      }


      //      var param = new
      //      {
      //         newHash = PasswordHash.Hash(passwordModel.NewPassword),
      //         userId
      //      };


      //      int rows = await conn.ExecuteAsync(sql, param, transaction);

      //      if (rows > 0)
      //      {
      //         await transaction.CommitAsync();
      //         return rows;
      //      }

      //      await transaction.RollbackAsync();

      //      return new AppError(["Ocorreu um erro ao atualizar a senha"]);

      //   }
      //   catch (Exception e)
      //   {
      //      await transaction.RollbackAsync();

      //      Console.WriteLine("exception UpdateUserPassword:\n");
      //      Console.WriteLine(e);

      //      return new AppError(["Ocorreu um erro ao atualizar a senha do usuario"]);

      //   }

      //}



      public async Task<OneOf<int, AppError>> DeleteUserAccount(string userId, DeleteAccountRequest deleteUser)
      {
         using var conn = _db.NewConnection();

         await conn.OpenAsync().ConfigureAwait(false);

         using var transaction = await conn.BeginTransactionAsync().ConfigureAwait(false);

         try
         {
            if (!await ComparePassword(userId, deleteUser.Password, conn, transaction))
            {
               return new AppError(400, "senha incorreta", "invalid_old_password");
            }

            int rows = await DeleteUser(userId, conn, transaction);

            if (rows == 1)
            {
               await transaction.CommitAsync();
               return rows;
            }

            await transaction.RollbackAsync();
         }
         catch (Exception e)
         {
            Console.WriteLine($"Exception {nameof(DeleteUserAccount)}\n");
            Console.WriteLine(e);
         }

         return new InternalErrorResult(["Ocorreu um erro ao deletar a conta do usuário"]);
      }




      private static async Task<int> DeleteUser(
         string userId,
         IDbConnection conn,
         IDbTransaction transaction)
      {
         const string sql =
         """
           DELETE FROM users
           WHERE id = @userId
          """;

         return await conn.ExecuteAsync(sql, new { userId }, transaction)
                          .ConfigureAwait(false);
      }



      private static async Task<bool> ComparePassword(
         string userId,
         string userPassword,
         IDbConnection conn,
         IDbTransaction? transaction = null)
      {
         var currentHash = await conn.QueryFirstOrDefaultAsync<string>(
            """
            SELECT password_hash FROM users
            WHERE id = @userId
            """,
            new { userId },
            transaction
         )
         .ConfigureAwait(false);


         if (currentHash is null || !PasswordHash.Compare(currentHash, userPassword))
         {
            return false;
         }

         return true;
      }


   }
}
