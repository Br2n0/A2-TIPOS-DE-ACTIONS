using Microsoft.AspNetCore.Mvc;
using TiposActions.Models;
using System.Text;
using System.Text.Json;

namespace TiposActions.Controllers
{
    public class ProdutoController : Controller
    {
        private static readonly List<Produto> _produtos = new()
        {
            new() { Id = 1, Nome = "Smartphone Samsung", Preco = 899.99m, Categoria = "Eletrônicos", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-30) },
            new() { Id = 2, Nome = "Notebook Dell", Preco = 2499.99m, Categoria = "Eletrônicos", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-25) },
            new() { Id = 3, Nome = "Camiseta Polo", Preco = 79.90m, Categoria = "Roupas", EmEstoque = false, DataCadastro = DateTime.Now.AddDays(-20) },
            new() { Id = 4, Nome = "Calça Jeans", Preco = 149.90m, Categoria = "Roupas", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-15) },
            new() { Id = 5, Nome = "Romance Bestseller", Preco = 39.90m, Categoria = "Livros", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-10) },
            new() { Id = 6, Nome = "Livro Técnico C#", Preco = 89.90m, Categoria = "Livros", EmEstoque = true, DataCadastro = DateTime.Now.AddDays(-5) }
        };

        // ViewResult Actions
        public IActionResult Index()
        {
            return View(_produtos);
        }

        public IActionResult Detalhes(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();
            return View(produto);
        }

        public IActionResult Categoria(string categoria)
        {
            var produtos = _produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
            ViewBag.Categoria = categoria;
            return View(produtos);
        }

        // JsonResult Actions
        public IActionResult ObterProdutosJson()
        {
            return Json(new { sucesso = true, dados = _produtos });
        }

        public IActionResult BuscarProduto(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return Json(new { sucesso = false, mensagem = "Produto não encontrado" });
            
            return Json(new { sucesso = true, dados = produto });
        }

        public IActionResult ProdutosPorCategoria(string categoria)
        {
            var produtos = _produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
            return Json(new { sucesso = true, dados = produtos, categoria });
        }

        // FileResult Actions
        public IActionResult ExportarCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Id,Nome,Preco,Categoria,Em Estoque,Data Cadastro");
            
            foreach (var produto in _produtos)
            {
                csv.AppendLine($"{produto.Id},{produto.Nome},{produto.Preco:F2},{produto.Categoria},{(produto.EmEstoque ? "Sim" : "Não")},{produto.DataCadastro:dd/MM/yyyy}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "produtos.csv");
        }

        public IActionResult RelatorioTxt()
        {
            var relatorio = new StringBuilder();
            relatorio.AppendLine("=== RELATÓRIO DE PRODUTOS ===");
            relatorio.AppendLine($"Data: {DateTime.Now:dd/MM/yyyy HH:mm}");
            relatorio.AppendLine();
            
            relatorio.AppendLine($"Total de produtos: {_produtos.Count}");
            relatorio.AppendLine($"Produtos em estoque: {_produtos.Count(p => p.EmEstoque)}");
            relatorio.AppendLine($"Produtos fora de estoque: {_produtos.Count(p => !p.EmEstoque)}");
            relatorio.AppendLine();
            
            var categorias = _produtos.GroupBy(p => p.Categoria);
            relatorio.AppendLine("=== POR CATEGORIA ===");
            foreach (var grupo in categorias)
            {
                relatorio.AppendLine($"{grupo.Key}: {grupo.Count()} produtos");
            }

            var bytes = Encoding.UTF8.GetBytes(relatorio.ToString());
            return File(bytes, "text/plain", "relatorio_produtos.txt");
        }

        public IActionResult ExportarJson()
        {
            var json = JsonSerializer.Serialize(_produtos, new JsonSerializerOptions { WriteIndented = true });
            var bytes = Encoding.UTF8.GetBytes(json);
            return File(bytes, "application/json", "produtos.json");
        }
    }
}
