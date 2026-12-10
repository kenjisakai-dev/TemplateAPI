using System.Diagnostics;

namespace TemplateAPI.Responses;

internal static class ApiErrorResponseFactory
{
    public static ApiErrorResponse Create(
        HttpContext context,
        IDictionary<string, string[]> errors,
        int status)
    {
        var typeError = status switch
        {
            StatusCodes.Status400BadRequest => "VALIDACAO_FALHOU",
            StatusCodes.Status404NotFound => "NAO_ENCONTRADO",
            StatusCodes.Status405MethodNotAllowed => "METODO_NAO_PERMITIDO",
            StatusCodes.Status415UnsupportedMediaType => "TIPO_CONTEUDO_NAO_SUPORTADO",
            StatusCodes.Status500InternalServerError => "ERRO_INTERNO",
            _ => $"ERRO_HTTP_{status}"
        };

        return new ApiErrorResponse(
            errors,
            null,
            status,
            typeError,
            Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier);
    }
}
