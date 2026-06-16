using System.Collections.Generic;

namespace SistemaEcomercio.Models
{
    public class RelatorioProdutosVM
    {
        public string NomeProduto { get; set; }
        public decimal PrecoProduto { get; set; }
        public string NomeCategoria { get; set; }
    }

    public class RelatorioCategoriasVM
    {
        public string NomeCategoria { get; set; }
        public decimal PrecoMedio { get; set; }
        public int QuantidadeProdutos { get; set; }
    }

    public class ViewModelRelatorioCompleto
    {
        public List<RelatorioProdutosVM> ProdutosRelatorio { get; set; }
        public List<RelatorioCategoriasVM> CategoriasRelatorio { get; set; }
    }
}