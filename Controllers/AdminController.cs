using Desapeguei.Data;
using Desapeguei.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Desapeguei.Controllers
{
    // Painel exclusivo do administrador: só quem estiver no papel "Admin"
    // consegue ver, editar ou apagar qualquer produto cadastrado no site.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _ambiente;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment ambiente)
        {
            _context = context;
            _ambiente = ambiente;
        }

        // GET /Admin
        // Lista TODOS os produtos cadastrados (inclusive os indisponíveis/ocultos)
        public async Task<IActionResult> Index(string? busca)
        {
            ViewData["TituloSite"] = "PAINEL ADMIN";

            var query = _context.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                var termo = busca.ToLower();
                query = query.Where(p =>
                    p.Titulo.ToLower().Contains(termo) ||
                    p.Categoria.ToLower().Contains(termo) ||
                    (p.CriadoPor ?? "").ToLower().Contains(termo));
            }

            var produtos = await query
                .OrderByDescending(p => p.DataCriacao)
                .ToListAsync();

            ViewData["Busca"] = busca;
            ViewData["TotalProdutos"] = produtos.Count;

            return View(produtos);
        }

        // GET /Admin/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            ViewData["TituloSite"] = "EDITAR PRODUTO";

            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            return View(produto);
        }

        // POST /Admin/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Produto produtoEditado, IFormFile? novaImagem)
        {
            if (id != produtoEditado.Id) return NotFound();

            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return NotFound();

            // Remove a validação de campos que não fazem parte do formulário de edição
            ModelState.Remove(nameof(Produto.CriadoPor));
            ModelState.Remove(nameof(Produto.ImagemUrl));

            if (!ModelState.IsValid)
            {
                ViewData["TituloSite"] = "EDITAR PRODUTO";
                produtoEditado.ImagemUrl = produto.ImagemUrl;
                produtoEditado.CriadoPor = produto.CriadoPor;
                return View(produtoEditado);
            }

            produto.Titulo = produtoEditado.Titulo;
            produto.Descricao = produtoEditado.Descricao;
            produto.Categoria = produtoEditado.Categoria;
            produto.Preco = produtoEditado.Preco;
            produto.Disponivel = produtoEditado.Disponivel;

            // Admin pode trocar a imagem do produto, se enviar uma nova
            if (novaImagem != null && novaImagem.Length > 0)
            {
                var pastaDestino = Path.Combine(_ambiente.WebRootPath, "img", "produtos");
                Directory.CreateDirectory(pastaDestino);

                var extensao = Path.GetExtension(novaImagem.FileName);
                var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
                var caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await novaImagem.CopyToAsync(stream);
                }

                produto.ImagemUrl = $"/img/produtos/{nomeArquivo}";
            }

            await _context.SaveChangesAsync();

            TempData["MensagemAdmin"] = $"Produto \"{produto.Titulo}\" atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Apagar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apagar(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();
                TempData["MensagemAdmin"] = $"Produto \"{produto.Titulo}\" apagado com sucesso.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/AlternarDisponibilidade/5
        // Oculta/exibe o produto no site sem precisar apagar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarDisponibilidade(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto != null)
            {
                produto.Disponivel = !produto.Disponivel;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
