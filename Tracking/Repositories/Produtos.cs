using Microsoft.EntityFrameworkCore;
using Tracking.Data;
using Tracking.Models;

namespace Tracking.Repositories
{
    public class Produtos : IProduto
    {
        private readonly AppDbContext _context;

        public Produtos(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddProdutoAsync(ProdutoRastreabilidade produto)
        {
            _context.ProdutoRastreabilidade.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProdutoAsync(int id)
        {
            var ProdutoExistente = await _context.ProdutoRastreabilidade.FindAsync(id);
            if (ProdutoExistente == null) {
                throw new Exception($"Produto com o Id {id}, não encontrado.");
            }
            _context.ProdutoRastreabilidade.Remove(ProdutoExistente);
            await _context.SaveChangesAsync();

        }
        
        public async Task<ProdutoRastreabilidade> GetProdutoByIdAsync(int id)
        {
            return await _context.ProdutoRastreabilidade.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<ProdutoRastreabilidade>> GetProdutosAsync()
        {
            return await _context.ProdutoRastreabilidade.ToListAsync();
        }

        public async Task UpdateProdutoAsync(ProdutoRastreabilidade produto)
        {
            var PrudutoExistente = await GetProdutoByIdAsync(produto.Id) ?? throw new Exception("Houve um erro na atualização do produto ");
            PrudutoExistente.NomeProduto = produto.NomeProduto;
            PrudutoExistente.NomeFornecedor = produto.NomeFornecedor;
            PrudutoExistente.OrgaoFiscalizador = produto.OrgaoFiscalizador;

            _context.ProdutoRastreabilidade.Update(PrudutoExistente);
            await _context.SaveChangesAsync();
        }
    }
}
