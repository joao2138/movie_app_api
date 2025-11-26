using MovieAPI.Data;

namespace MovieAPI.Model.Errors
{
   public class ConflictResponse(
      string message,
      string errorCode = "conflict",
      List<string>? erros = null) : AppError(409, message, errorCode, erros);
}
