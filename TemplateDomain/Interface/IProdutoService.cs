using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateDomain.Interface;

public interface IProdutoService
{
    Task CriarProduto(ProdutoRequest request, CancellationToken cancellationToken);
    Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken);
}
