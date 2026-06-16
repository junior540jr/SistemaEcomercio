using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.EntityFrameworkCore;
using SistemaEcomercio.Models;
using SistemaEcomercio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ProdutoController : Controller
{
    private readonly RelacionamentoContext _context;

    public ProdutoController(RelacionamentoContext context)
    {
        _context = context;
    }

    // GET: PRODUTOS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Produtos.Include(p => p.Categoria).ToListAsync());
    }

    // GET: PRODUTOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    // GET: PRODUTOS/Create
    public IActionResult Create()
    {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
        return View();
    }

    // POST: PRODUTOS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Preco,QuantidadeEstoque,CategoriaId")] Produto produto)
    {
        ModelState.Remove("Categoria");

        if (ModelState.IsValid)
        {
            _context.Add(produto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome", produto.CategoriaId);
        return View(produto);
    }

    // GET: PRODUTOS/Edit/5
 
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
        {
            return NotFound();
        }

        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome", produto.CategoriaId);
        return View(produto);
    }

    // POST: PRODUTOS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,Preco,QuantidadeEstoque,CategoriaId")] Produto produto)
    {
        if (id != produto.Id)
        {
            return NotFound();
        }

        ModelState.Remove("Categoria");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(produto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutoExists(produto.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome", produto.CategoriaId);
        return View(produto);
    }

    // GET: PRODUTOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (produto == null)
        {
            return NotFound();
        }

        return View(produto);
    }

    // POST: PRODUTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto != null)
        {
            _context.Produtos.Remove(produto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProdutoExists(int? id)
    {
        return _context.Produtos.Any(e => e.Id == id);
    }
    
    public async Task<IActionResult> Relatorios()
    {
        var consulta1 = await _context.Produtos
            .OrderByDescending(p => p.Preco)
            .Select(p => new RelatorioProdutosVM
            {
                NomeProduto = p.Nome,
                PrecoProduto = p.Preco,
                NomeCategoria = p.Categoria != null ? p.Categoria.Nome : "Sem Categoria"
            })
            .ToListAsync();

        ViewBag.ValorTotalEstoque = await _context.Produtos.SumAsync(p => p.Preco * p.QuantidadeEstoque);
        ViewBag.TotalItensFisicos = await _context.Produtos.SumAsync(p => p.QuantidadeEstoque);

        var consulta3 = await _context.Produtos
            .Where(p => p.QuantidadeEstoque > 0)
            .GroupBy(p => p.Categoria.Nome)
            .Where(grupo => grupo.Average(p => p.Preco) > 100.00m)
            .Select(grupo => new RelatorioCategoriasVM
            {
                NomeCategoria = grupo.Key,
                PrecoMedio = grupo.Average(p => p.Preco),
                QuantidadeProdutos = grupo.Count()
            })
            .ToListAsync();

        var modeloRelatorio = new ViewModelRelatorioCompleto
        {
            ProdutosRelatorio = consulta1,
            CategoriasRelatorio = consulta3
        };

        return View(modeloRelatorio);
    }
}