using Microsoft.AspNetCore.Mvc;
using TiposActions.Models;
using System.Text;

namespace TiposActions.Controllers
{
    public class DemoController : Controller
    {
        // Lista estática para demonstração
        private static List<DemoModel> _dados = new List<DemoModel>
        {
            new DemoModel { Id = 1, Nome = "Item 1", Descricao = "Primeira demonstração", DataCriacao = DateTime.Now.AddDays(-5) },
            new DemoModel { Id = 2, Nome = "Item 2", Descricao = "Segunda demonstração", DataCriacao = DateTime.Now.AddDays(-3) },
            new DemoModel { Id = 3, Nome = "Item 3", Descricao = "Terceira demonstração", DataCriacao = DateTime.Now.AddDays(-1) }
        };

        // 1. ViewResult - Retorna uma view
        public ViewResult Index()
        {
            return View(_dados);
        }

        // ViewResult com dados específicos
        public ViewResult Detalhes(int id)
        {
            var item = _dados.FirstOrDefault(d => d.Id == id);
            if (item == null)
            {
                item = new DemoModel { Id = 0, Nome = "Não encontrado", Descricao = "Item não encontrado" };
            }
            return View(item);
        }

        // 2. JsonResult - Retorna dados em formato JSON
        public JsonResult ObterDadosJson()
        {
            var resultado = new
            {
                sucesso = true,
                mensagem = "Dados obtidos com sucesso",
                total = _dados.Count,
                dados = _dados.Select(d => new {
                    d.Id,
                    d.Nome,
                    d.Descricao,
                    DataFormatada = d.DataCriacao.ToString("dd/MM/yyyy"),
                    d.Ativo
                })
            };

            return Json(resultado);
        }

        // JsonResult com parâmetro
        public JsonResult ObterItemJson(int id)
        {
            var item = _dados.FirstOrDefault(d => d.Id == id);
            
            if (item == null)
            {
                return Json(new { sucesso = false, mensagem = "Item não encontrado" });
            }

            return Json(new { 
                sucesso = true, 
                item = new {
                    item.Id,
                    item.Nome,
                    item.Descricao,
                    DataFormatada = item.DataCriacao.ToString("dd/MM/yyyy HH:mm"),
                    item.Ativo
                }
            });
        }

        // 3. FileResult - Retorna arquivos
        public FileResult BaixarCsv()
        {
            var csv = new StringBuilder();
            csv.AppendLine("Id,Nome,Descrição,Data de Criação,Ativo");
            
            foreach (var item in _dados)
            {
                csv.AppendLine($"{item.Id},{item.Nome},{item.Descricao},{item.DataCriacao:dd/MM/yyyy},{(item.Ativo ? "Sim" : "Não")}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "dados-demo.csv");
        }

        // FileResult - Gerar arquivo de texto
        public FileResult BaixarTxt()
        {
            var conteudo = new StringBuilder();
            conteudo.AppendLine("=== RELATÓRIO DE DEMONSTRAÇÃO ===");
            conteudo.AppendLine($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            conteudo.AppendLine($"Total de itens: {_dados.Count}");
            conteudo.AppendLine("");
            
            foreach (var item in _dados)
            {
                conteudo.AppendLine($"ID: {item.Id}");
                conteudo.AppendLine($"Nome: {item.Nome}");
                conteudo.AppendLine($"Descrição: {item.Descricao}");
                conteudo.AppendLine($"Data: {item.DataCriacao:dd/MM/yyyy}");
                conteudo.AppendLine($"Ativo: {(item.Ativo ? "Sim" : "Não")}");
                conteudo.AppendLine("---");
            }

            var bytes = Encoding.UTF8.GetBytes(conteudo.ToString());
            return File(bytes, "text/plain", "relatorio-demo.txt");
        }

        // FileResult - Arquivo PDF simples (conteúdo de texto)
        public FileResult BaixarPdf()
        {
            var conteudo = "%PDF-1.4\n1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R >>\nendobj\n4 0 obj\n<< /Length 44 >>\nstream\nBT\n/F1 12 Tf\n100 700 Td\n(Demonstração de FileResult) Tj\nET\nendstream\nendobj\nxref\n0 5\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n0000000115 00000 n \n0000000214 00000 n \ntrailer\n<< /Size 5 /Root 1 0 R >>\nstartxref\n309\n%%EOF";
            var bytes = Encoding.UTF8.GetBytes(conteudo);
            return File(bytes, "application/pdf", "demo.pdf");
        }
    }
}
