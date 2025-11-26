using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Data;
using MovieAPI.Data.Extensions;
using MovieAPI.Model;
using MovieAPI.Model.DAO;
using MovieAPI.Model.request;
using MovieAPI.Services;

namespace MovieAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class AuthController(AuthDAO authDAO, TokenGenerator tokenGenerator, RefreshTokenService tokenService) : ControllerBase
   {
      private readonly AuthDAO _authDAO = authDAO;
      private readonly TokenGenerator _tokenGenerator = tokenGenerator;
      private readonly RefreshTokenService _refreshTokenService = tokenService;



      [HttpPost("login")]
      public async Task<IActionResult> Login(LoginRequest request)
      {
         var result = await _authDAO.Login(request);

         if (result.IsT0) //T0 = ok
         {
            UserModel user = result.AsT0;

            var token = _tokenGenerator.CreateToken(user);
            string? refreshToken = null;

            if (request.RememberMe)
            {
               refreshToken = _tokenGenerator.CreateRefreshToken();
               await _refreshTokenService.SaveRefreshToken(user.Id, refreshToken);
            }

            var response = new TokenResponse(token, refreshToken ?? "");

            return Ok(response);
         }

         //appError
         return result.AsT1;
      }



      [Authorize, HttpPost("logout"), HttpGet("logout")]
      public async Task<IActionResult> Logout()
      {
         var userId = User.GetUserId().ToString();

         await _refreshTokenService.RemoveRefreshToken(userId);
         return NoContent();
      }



      [HttpPost("refresh")]
      [Authorize(AuthenticationSchemes = "RefreshScheme")]
      public async Task<IActionResult> Refresh(RefreshTokenRequest request)
      {
         var userId = User.GetUserId().ToString();

         var userModel = await _authDAO.ValidateRefreshToken(userId, request)
                                              .ConfigureAwait(false);

         if (userModel is null) return new AppError(401, "unathorized", "invalid_refresh_token");


         var token = _tokenGenerator.CreateToken(userModel);
         var refreshToken = _tokenGenerator.CreateRefreshToken();

         await _refreshTokenService.SaveRefreshToken(userId, refreshToken);

         return Ok(new TokenResponse(token, refreshToken));
      }



      [Authorize, HttpGet, HttpPost, HttpHead]
      public IActionResult IsAuthenticated() => NoContent();
   }
}
