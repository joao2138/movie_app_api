using MovieAPI.Model.Errors;

namespace MovieAPI.Data
{

   public class ExceptionHandlingMiddleware(RequestDelegate next)
   {
      private readonly RequestDelegate _next = next;


      public async Task InvokeAsync(HttpContext context)
      {
         try
         {
            await _next(context);
         }
         catch (OperationCanceledException)
         {

            return;
         }
         catch (Exception e)
         {
            if (e.Message.Contains("Id do usuário", StringComparison.OrdinalIgnoreCase))
            {
               var error = new AppError(404, "usuario não encontrado", "user_not_found");

               await error.WriteResponseBodyAsync(context);
               return;
            }

            var errorResult = new InternalErrorResult();

            await errorResult.WriteResponseBodyAsync(context);

            Console.WriteLine($"[Global {nameof(ExceptionHandlingMiddleware)}]");

            Console.WriteLine($"{e.Message}\n");

            Console.WriteLine(e);
            return;
         }
      }
   }

}
