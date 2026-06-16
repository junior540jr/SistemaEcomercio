using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.EntityFrameworkCore;
using SistemaEcomercio.Models;
using SistemaEcomercio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CategoriaController : Controller
{
    private readonly RelacionamentoContext _context;

    public CategoriaController(RelacionamentoContext context)
    {
        _context = context;
    }

    // GET: Categoria
    public async Task<IActionResult> Index()
    {
        return View(await _context.Categorias.ToListAsync());
    }

    // GET: Categoria/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (categoria == null)
        {
            return NotFound();
        }

        return View(categoria);
    }

    // GET: Categoria/Create
    public IActionResult Create()
    {
        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome");
        return View();
    }

    // POST: Categoria/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Setor")] Categoria categoria, int produtoId)
    {
        ModelState.Remove("Produtos");

        if (ModelState.IsValid)
        {
            _context.Add(categoria);
            await _context.SaveChangesAsync(); 

            var produtoSelecionado = await _context.Produtos.FindAsync(produtoId);
            if (produtoSelecionado != null)
            {
                produtoSelecionado.CategoriaId = categoria.Id;
                _context.Update(produtoSelecionado);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome", produtoId);
        return View(categoria);
    }

    // GET: Categoria/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias.Include(c => c.Produtos).FirstOrDefaultAsync(c => c.Id == id);
        if (categoria == null)
        {
            return NotFound();
        }

        var primeiroProdutoId = categoria.Produtos?.FirstOrDefault()?.Id;

        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome", primeiroProdutoId);
        return View(categoria);
    }

    // POST: Categoria/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,Setor")] Categoria categoria, int produtoId)
    {
        if (id != categoria.Id)
        {
            return NotFound();
        }

        ModelState.Remove("Produtos");

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(categoria);
                await _context.SaveChangesAsync();

                var produtoNovo = await _context.Produtos.FindAsync(produtoId);
                if (produtoNovo != null)
                {
                    produtoNovo.CategoriaId = categoria.Id;
                    _context.Update(produtoNovo);
                    await _context.SaveChangesAsync();
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriaExists(categoria.Id))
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

        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome", produtoId);
        return View(categoria);
    }

    // GET: Categoria/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(m => m.Id == id);

        if (categoria == null)
        {
            return NotFound();
        }

        return View(categoria);
    }

    // POST: Categoria/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria != null)
        {
            _context.Categorias.Remove(categoria);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CategoriaExists(int id)
    {
        return _context.Categorias.Any(e => e.Id == id);
    }
}