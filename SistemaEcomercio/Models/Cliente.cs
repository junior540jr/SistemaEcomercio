using System.ComponentModel.DataAnnotations;

namespace SistemaEcomercio.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
        [StringLength(150)]
        public string Email { get; set; }

        public virtual ICollection<Produto> ProdutosFavoritos { get; set; } = new List<Produto>();
    }
}