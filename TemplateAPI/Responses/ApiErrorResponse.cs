namespace TemplateAPI.Responses;

/// <summary>Resposta padronizada para erros da API.</summary>
public sealed record ApiErrorResponse(
    IDictionary<string, string[]> Erro,
    object? Data,
    int Status,
    string TypeError,
    string TraceId);
