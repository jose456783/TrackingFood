using Tracking.Models;

namespace Tracking.Repositories
{
    public interface IProduto
    {
            Task<IEnumerable<ProdutoRastreabilidade>> GetProdutosAsync();
            Task<ProdutoRastreabilidade> GetProdutoByIdAsync(int id);
            Task AddProdutoAsync(ProdutoRastreabilidade produto);
            Task UpdateProdutoAsync(ProdutoRastreabilidade produto);
            Task DeleteProdutoAsync(int id);
    }
}
