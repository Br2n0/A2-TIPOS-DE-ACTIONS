using System.ComponentModel.DataAnnotations;

namespace TiposActions.Models
{
    public class DemoModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;
        
        [Display(Name = "Descrição")]
        public string Descricao { get; set; } = string.Empty;
        
        [Display(Name = "Data de Criação")]
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        
        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;
    }
}
