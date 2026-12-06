using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateDomain.Interface;

public interface IProdutoService
{
    Task<ProdutoResponse> CriarProduto(ProdutoRequest request, CancellationToken cancellationToken);
    Task<ProdutoResponse?> ObterProdutoPorId(int id, CancellationToken cancellationToken);
    Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken);
}
