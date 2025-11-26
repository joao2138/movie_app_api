namespace MovieAPI.Data.Extensions
{
   public static class HttpRequestExtension
   {
      public static string GetHostScheme(this HttpRequest httpRequest)
         => $"{httpRequest.Scheme}://{httpRequest.Host}";

   }
}
