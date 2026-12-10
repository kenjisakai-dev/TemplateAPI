using Microsoft.AspNetCore.Mvc;
using TemplateAPI.Middleware;
using TemplateAPI.Responses;

namespace TemplateAPI.Extensions;

internal static class ApiErrorHandlingExtensions
{
    public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value is { Errors.Count: > 0 })
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors
                            .Select(error => string.IsNullOrEmpty(error.ErrorMessage)
                                ? "Valor inválido."
                                : error.ErrorMessage)
                            .ToArray());

                return new BadRequestObjectResult(
                    ApiErrorResponseFactory.Create(context.HttpContext, errors, StatusCodes.Status400BadRequest));
            };
        });

        services.AddExceptionHandler<ApiExceptionHandler>();
        services.AddProblemDetails();
        return services;
    }

    public static IApplicationBuilder UseApiErrorHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages(async statusContext =>
        {
            var response = statusContext.HttpContext.Response;
            var message = response.StatusCode switch
            {
                StatusCodes.Status404NotFound => "Recurso não encontrado.",
                StatusCodes.Status405MethodNotAllowed => "Método não permitido.",
                StatusCodes.Status415UnsupportedMediaType => "Tipo de conteúdo não suportado.",
                _ => "Não foi possível processar a requisição."
            };
            var errors = new Dictionary<string, string[]> { ["global"] = [message] };
            await response.WriteAsJsonAsync(
                ApiErrorResponseFactory.Create(statusContext.HttpContext, errors, response.StatusCode),
                statusContext.HttpContext.RequestAborted);
        });

        return app;
    }
}
