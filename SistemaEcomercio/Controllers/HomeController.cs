using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEcomercio.Models;
using SistemaEcomercio;
using System.Diagnostics;

namespace SistemaEcomercio.Controllers
{
    public class HomeController : Controller
    {
        private readonly RelacionamentoContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, RelacionamentoContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar)
        {
            var modelo = new HomePesquisaVM
            {
                TermoPesquisa = buscar
            };

            var query = _context.Produtos.Include(p => p.Categoria).AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.Nome.Contains(buscar) ||
                                         (p.Categoria != null && p.Categoria.Nome.Contains(buscar)));
            }

            modelo.Produtos = await query.ToListAsync();

            return View(modelo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}


public class HomePesquisaVM
{
    public string? TermoPesquisa { get; set; }
    public List<Produto> Produtos { get; set; } = new List<Produto>();
}