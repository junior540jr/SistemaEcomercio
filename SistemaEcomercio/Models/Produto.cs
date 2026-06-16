using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEcomercio.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(150)]
        public string Nome { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] 
        public decimal Preco { get; set; }

        [Required]
        [Display(Name = "Quantidade em Estoque")]
        public int QuantidadeEstoque { get; set; }

       
        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }

        public virtual ICollection<Cliente> ClientesQueFavoritaram { get; set; } = new List<Cliente>();
    }
}