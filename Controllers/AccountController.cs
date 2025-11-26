using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Data.Extensions;
using MovieAPI.Model.DAO;
using MovieAPI.Model.request;
using MovieAPI.Services;

namespace MovieAPI.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
   public class AccountController : ControllerBase
   {
      private readonly AccountDAO _accountDAO;
      private readonly CreateUserService _createUserService;


      public AccountController(AccountDAO accountDAO, CreateUserService createUserService)
      {
         _accountDAO = accountDAO;
         _createUserService = createUserService;
      }


      [HttpPost("register")]
      public async Task<IActionResult> Register(RegisterRequest request)
      {
         var result = await _createUserService.Create(request);

         return result.Match<IActionResult>(
            Ok,
            error => error
         );
      }



      [Authorize, HttpGet("profile")]
      public async Task<IActionResult> Profile()
      {
         var userId = User.GetUserId();

         return Ok(await _accountDAO.GetUserById(userId));
      }



   }
}
