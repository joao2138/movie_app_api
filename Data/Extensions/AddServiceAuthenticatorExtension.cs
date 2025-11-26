using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MovieAPI.Data.Extensions
{
   public static class AddServiceAuthenticatorExtension
   {

      public static void AddServiceAuthenticator(this WebApplicationBuilder builder)
      {
         builder.Services.AddAuthentication(opt =>
         {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
         })
         .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, x =>
         {
            var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);
            var isDevelopment = builder.Environment.IsDevelopment();

            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
               ValidateIssuerSigningKey = true,
               ValidateLifetime = true,
               IssuerSigningKey = new SymmetricSecurityKey(key),
               ValidateIssuer = false,
               ValidateAudience = false,
               ClockSkew = isDevelopment ? TimeSpan.Zero : TimeSpan.FromMinutes(5),
            };


            x.Events = new()
            {
               OnChallenge = async context =>
               {
                  context.HandleResponse();

                  if (context.AuthenticateFailure is SecurityTokenExpiredException)
                  {
                     var errorResponse = new AppError(401, "Token expirado", "token_expired");

                     await errorResponse.WriteResponseBodyAsync(context.HttpContext);
                     return;
                  }


                  var genericError = new AppError(401, "Token inválido", "unauthorized");

                  await genericError.WriteResponseBodyAsync(context.HttpContext);
                  return;
               },



               OnForbidden = async context =>
               {
                  var errorResponse = new AppError(403, "forbid", "forbidden");

                  await errorResponse.WriteResponseBodyAsync(context.HttpContext);
                  return;
               },


            };
         })
         .AddJwtBearer("RefreshScheme", x =>
         {
            var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);
            int maxRefreshAge = int.Parse(builder.Configuration["Jwt:MaxTimeTokenCanBeRefreshedDays"]!);

            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
               ValidateIssuerSigningKey = true,
               ValidateLifetime = true,
               IssuerSigningKey = new SymmetricSecurityKey(key),
               ValidateIssuer = false,
               ValidateAudience = false,
               ClockSkew = TimeSpan.FromDays(maxRefreshAge),
            };

            x.Events = new()
            {
               OnChallenge = async context =>
               {
                  context.HandleResponse();

                  if (context.AuthenticateFailure is SecurityTokenExpiredException)
                  {
                     var errorResponse = new AppError(401, "Token expirado", "token_expired");

                     await errorResponse.WriteResponseBodyAsync(context.HttpContext);
                     return;
                  }


                  var genericError = new AppError(401, "Token inválido", "unauthorized");

                  await genericError.WriteResponseBodyAsync(context.HttpContext);
                  return;
               },



               OnForbidden = async context =>
               {
                  var errorResponse = new AppError(403, "forbid", "forbidden");

                  await errorResponse.WriteResponseBodyAsync(context.HttpContext);
                  return;
               },


            };
         })
         ;



      }
   }
}
