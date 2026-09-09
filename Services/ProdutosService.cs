using Desapeguei.Controllers;
using Desapeguei.Models;
using Desapeguei.Repositories;

namespace Desapeguei.Services
{
    public class ProdutoService
    {
        private readonly ProdutoRepository _repository;
        private readonly IWebHostEnvironment _ambiente;

        public ProdutoService(
            ProdutoRepository repository,
            IWebHostEnvironment ambiente)
        {
            _repository = repository;
            _ambiente = ambiente;
        }

        public async Task<List<Produto>> GetAllAsync(string? categoria)
        {
            return await _repository.GetAllAsync(categoria);
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Produto> CreateAsync(
            ProdutoInput input,
            string? usuario)
        {
            if (string.IsNullOrWhiteSpace(input.Titulo))
                throw new ArgumentException("O título é obrigatório.");

            if (string.IsNullOrWhiteSpace(input.Descricao))
                throw new ArgumentException("A descrição é obrigatória.");

            if (string.IsNullOrWhiteSpace(input.Categoria))
                throw new ArgumentException("A categoria é obrigatória.");

            if (input.Preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero.");

            var produto = new Produto
            {
                Descricao = input.Descricao.Trim(),
                Categoria = input.Categoria.Trim(),
                Preco = input.Preco,
                CriadoPor = usuario,
                DataCriacao = DateTime.UtcNow,
                Disponivel = true
            };

            if (input.Imagem != null)
            {
                produto.ImagemUrl = await SalvarImagemAsync(input.Imagem);
            }

            await _repository.AddAsync(produto);
            await _repository.SaveChangesAsync();

            return produto;
        }

        public async Task<Produto?> UpdateAsync(
            int id,
            ProdutoInput input)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return null;

            if (string.IsNullOrWhiteSpace(input.Titulo))
                throw new ArgumentException("O título é obrigatório.");

            if (string.IsNullOrWhiteSpace(input.Descricao))
                throw new ArgumentException("A descrição é obrigatória.");

            if (string.IsNullOrWhiteSpace(input.Categoria))
                throw new ArgumentException("A categoria é obrigatória.");

            if (input.Preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero.");

            produto.Titulo = input.Titulo.Trim();
            produto.Descricao = input.Descricao.Trim();
            produto.Categoria = input.Categoria.Trim();
            produto.Preco = input.Preco;

            if (input.Imagem != null)
            {
                produto.ImagemUrl = await SalvarImagemAsync(input.Imagem);
            }

            await _repository.SaveChangesAsync();

            return produto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return false;

            _repository.Delete(produto);

            await _repository.SaveChangesAsync();

            return true;
        }

        private async Task<string> SalvarImagemAsync(IFormFile imagem)
        {
            var pasta = Path.Combine(
                _ambiente.WebRootPath,
                "img",
                "produtos");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(imagem.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";

            var caminho = Path.Combine(pasta, nomeArquivo);

            using var stream = new FileStream(
                caminho,
                FileMode.Create);

            await imagem.CopyToAsync(stream);

            return $"/img/produtos/{nomeArquivo}";
        }
    }
}
