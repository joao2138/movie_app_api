namespace MovieAPI.Data.Extensions
{
   public static class AppErrorStatusCodeValidator
   {
      private static readonly HashSet<int> ErrosCodes =
      [
          400, 401, 403, 404, 405, 408, 409, 429, 500, 501, 502, 503
      ];


      public static void ThrowIfStatusCodeIsInvalid(this AppError _,int statusCode)
      {
         if (!ErrosCodes.Contains(statusCode))
         {
            throw new ArgumentException(
               $"Status code '{statusCode}' invalido para construtor de {nameof(AppError)}"
            );
         }


      }
   }
}
