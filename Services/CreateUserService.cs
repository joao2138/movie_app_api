using Microsoft.Data.Sqlite;
using MovieAPI.Data;
using MovieAPI.Model;
using MovieAPI.Model.DAO;
using MovieAPI.Model.Errors;
using MovieAPI.Model.request;
using OneOf;

namespace MovieAPI.Services
{
   public class CreateUserService
   {
      private readonly AccountDAO _accountDAO;
      private readonly TokenGenerator _tokenGenerator;
      private readonly RefreshTokenService _refreshTokenService;
      private readonly AppDbProvider _appDb;


      public CreateUserService(AccountDAO accountDAO, TokenGenerator tokenGenerator, AppDbProvider appDb, RefreshTokenService tokenService)
      {
         _accountDAO = accountDAO;
         _tokenGenerator = tokenGenerator;
         _appDb = appDb;
         _refreshTokenService = tokenService;
      }



      public async Task<OneOf<TokenResponse, AppError>> Create(RegisterRequest request)
      {
         using var conn = _appDb.NewConnection();
         await conn.OpenAsync().ConfigureAwait(false);

         using var transaction = conn.BeginTransaction();

         try
         {
            var user = await _accountDAO.CreateUser(conn, transaction, request);

            var token = _tokenGenerator.CreateToken(user);

            string? refreshToken = null;

            if (request.RememberMe)
            {
               refreshToken = _tokenGenerator.CreateRefreshToken();

               await _refreshTokenService.SaveRefreshToken(conn, transaction, user.Id, refreshToken);
            }

            transaction.Commit();

            return new TokenResponse(token, refreshToken ?? "");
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
               return new ConflictResponse(
                  "Nome de usuario não disponivel", "user_name_not_available"
               );
            }

            Console.WriteLine("Erro sqlite CreateUser\n");
            Console.WriteLine(e);
         }
         catch (Exception e)
         {
            await transaction.RollbackAsync();

            Console.WriteLine("Exception CreateUser \n");
            Console.WriteLine(e);
         }

         return new InternalErrorResult(["Ocorreu um erro ao cadastrar usuario"]);
      }



   }

}

