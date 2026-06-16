using System.ComponentModel.DataAnnotations;

namespace SistemaEcomercio.Models
{
    public class Categoria
    {
        [Key] 
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(50)]
        public string Setor { get; set; }

        public virtual ICollection<Produto>? Produtos { get; set; } = new List<Produto>();
    }
}
