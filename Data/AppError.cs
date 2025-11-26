using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Data.Extensions;

namespace MovieAPI.Data
{
   public class AppError : IActionResult
   {

      public AppError(int statusCode, string message, string errorCode, IEnumerable<string>? errors = null)
      {
         this.ThrowIfStatusCodeIsInvalid(statusCode);

         StatusCode = statusCode;
         Message = message;
         ErrorCode = errorCode;
         Errors = errors ?? [];
      }


      public string Message { get; init; }

      public string Instance { get; private set; } = string.Empty;

      public string ErrorCode { get; init; }

      public IEnumerable<string> Errors { get; }

      [JsonIgnore]
      public int StatusCode { get; init; }




      public Task ExecuteResultAsync(ActionContext context)
      {
         var httpContext = context.HttpContext;

         httpContext.Response.StatusCode = StatusCode;
         httpContext.Response.ContentType = "application/json; charset=utf-8";

         Instance = $"{httpContext.Request.Method} - {httpContext.Request.Path}";

         var json = JsonSerializer.Serialize(this, JsonSerializerOptions.Web);

         return httpContext.Response.WriteAsync(json);
      }



      public Task WriteResponseBodyAsync(
         HttpContext context,
         CancellationToken cancellationToken = default)
      {
         context.Response.StatusCode = StatusCode;
         context.Response.ContentType = "application/json; charset=utf-8";

         Instance = $"{context.Request.Method} - {context.Request.Path}";

         var json = JsonSerializer.Serialize(this, JsonSerializerOptions.Web);

         return context.Response.WriteAsync(json, cancellationToken);
      }


   }
}
