using MovieAPI.Data;

namespace MovieAPI.Model.Errors
{
   public class InternalErrorResult(
      List<string>? erros = null,
      string message = "Ocorreu um erro ao processar sua solicitação"
   )
      : AppError(500, message, "internal_server_error", erros);

}
