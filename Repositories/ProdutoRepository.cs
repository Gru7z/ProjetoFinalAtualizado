using Desapeguei.Data;
using Desapeguei.Models;
using Microsoft.EntityFrameworkCore;

namespace Desapeguei.Repositories
{
    public class ProdutoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Produto>> GetAllAsync(string? categoria)
        {
            var query = _context.Produtos
                .Where(p => p.Disponivel)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                query = query.Where(p =>
                    p.Categoria.ToLower() == categoria.ToLower());
            }

            return await query
                .OrderByDescending(p => p.DataCriacao)
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
        }

        public void Delete(Produto produto)
        {
            _context.Produtos.Remove(produto);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
