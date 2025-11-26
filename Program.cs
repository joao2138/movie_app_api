using MovieAPI.Data;
using MovieAPI.Data.Extensions;
using MovieAPI.Model.DAO;
using MovieAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureBuilder();


builder.Services.AddSingleton<AppDbProvider>();
builder.Services.AddSingleton<TokenGenerator>();

builder.Services.AddScoped<AuthDAO>();
builder.Services.AddScoped<AccountDAO>();
builder.Services.AddScoped<CreateUserService>();
builder.Services.AddScoped<RefreshTokenService>();
builder.Services.AddScoped<MovieDAO>();



var app = builder.Build();

app.Use(async (context, next) =>
{
   if (context.Request.Method != HttpMethods.Options)
      await Task.Delay(600); //pequeno delay global

   await next(context);
});

app.ConfigurePipeLine();

app.Run();
