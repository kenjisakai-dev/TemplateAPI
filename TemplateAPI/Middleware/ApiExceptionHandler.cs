using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TemplateAPI.Responses;

namespace TemplateAPI.Middleware;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int status;
        IDictionary<string, string[]> errors;

        if (exception is ValidationException validationException)
        {
            status = StatusCodes.Status400BadRequest;
            errors = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());
        }
        else
        {
            status = StatusCodes.Status500InternalServerError;
            errors = new Dictionary<string, string[]>
            {
                ["global"] = ["Ocorreu um erro interno ao processar a requisição."]
            };
        }

        var errorResponse = ApiErrorResponseFactory.Create(context, errors, status);
        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Erro não tratado ao processar a requisição. TraceId: {TraceId}", errorResponse.TraceId);
        }

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
        return true;
    }
}
