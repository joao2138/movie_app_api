using Microsoft.AspNetCore.Mvc;

namespace MovieAPI.Data.Extensions
{
   public static class ConfigureBuilderExtension
   {
      public static void ConfigureBuilder(this WebApplicationBuilder builder)
      {
         builder.Services.AddControllers();

         builder.Services.AddOpenApi();

         builder.Services.AddCors(options =>
         {
            options.AddPolicy("AllowAll", policy =>
            {
               policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            });
         });

         builder.Services.Configure<ApiBehaviorOptions>(options =>
         {
            options.InvalidModelStateResponseFactory = context =>
            {
               var errors = context.ModelState
                   .Where(e => e.Value?.Errors.Count > 0)
                   .SelectMany(e => e.Value?.Errors ?? [])
                   .Select(e => e.ErrorMessage);

               var errorResult = new AppError(400,
                  message: "Um ou mais itens não passaram na validação",
                  errorCode: "validation_problem",
                  errors
               );

               return errorResult;
            };
         });

         builder.Services.AddAuthorizationPolicies();
         builder.AddServiceAuthenticator();
      }
   }
}
