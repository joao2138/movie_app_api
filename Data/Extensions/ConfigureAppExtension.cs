using Scalar.AspNetCore;

namespace MovieAPI.Data.Extensions
{
   public static class ConfigureAppExtension
   {
      public static void ConfigurePipeLine(this WebApplication app)
      {
         app.UseMiddleware<ExceptionHandlingMiddleware>();

         if (app.Environment.IsDevelopment())
         {
            app.MapOpenApi();
            app.MapScalarApiReference();
         }

         app.UseCors("AllowAll");       

         app.UseStaticFiles(new StaticFileOptions
         {
            OnPrepareResponse = ctx =>
               ctx.Context.Response.Headers.CacheControl = "public, max-age=604800"
         });

         app.UseAuthentication();
         app.UseAuthorization();

         app.MapControllers();





      }
   }
}
