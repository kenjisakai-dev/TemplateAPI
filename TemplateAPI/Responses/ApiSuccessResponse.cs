namespace TemplateAPI.Responses;

/// <summary>Resposta padronizada para operações bem-sucedidas da API.</summary>
public sealed record ApiSuccessResponse<T>(T Data, int Status)
{
    public IDictionary<string, string[]>? Erro => null;
}
