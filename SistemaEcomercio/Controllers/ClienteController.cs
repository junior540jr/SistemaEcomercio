using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.EntityFrameworkCore;
using SistemaEcomercio.Models;
using SistemaEcomercio;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ClienteController : Controller
{
    private readonly RelacionamentoContext _context;

    public ClienteController(RelacionamentoContext context)
    {
        _context = context;
    }

    // GET: CLIENTE
    public async Task<IActionResult> Index()
    {
        return View(await _context.Clientes.Include(c => c.ProdutosFavoritos).ToListAsync());
    }

    // GET: CLIENTE/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .Include(c => c.ProdutosFavoritos)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    // GET: CLIENTE/Create   
    public IActionResult Create()
    {
        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome");
        return View();
    }

    // POST: CLIENTE/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nome,Email")] Cliente cliente, int produtoId)
    {
        ModelState.Remove("ProdutosFavoritos");

        if (ModelState.IsValid)
        {
            var produtoSelecionado = await _context.Produtos.FindAsync(produtoId);
            if (produtoSelecionado != null)
            {
                cliente.ProdutosFavoritos.Add(produtoSelecionado);
            }

            _context.Add(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome", produtoId);
        return View(cliente);
    }

    // GET: CLIENTE/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.Include(c => c.ProdutosFavoritos).FirstOrDefaultAsync(c => c.Id == id);
        if (cliente == null)
        {
            return NotFound();
        }

        var primeiroFavoritoId = cliente.ProdutosFavoritos.FirstOrDefault()?.Id;

        ViewData["ProdutoId"] = new SelectList(_context.Produtos, "Id", "Nome", primeiroFavoritoId);
        return View(cliente);
    }

    // POST: CLIENTE/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nome,Email")] Cliente cliente, int produtoId)
    {
        if (id != cliente.Id)
        {
            return NotFound();
        }

        ModelState.Remove("ProdutosFavoritos");

        if (ModelState.IsValid)
        {
            try
            {
                var clienteBanco = await _context.Clientes.Include(c => c.ProdutosFavoritos).FirstOrDefaultAsync(c => c.Id == id);
                if (clienteBanco == null) return NotFound();

                clienteBanco.Nome = cliente.Nome;
                clienteBanco.Email = cliente.Email;

                clienteBanco.ProdutosFavoritos.Clear();
                var produtoNovo = await _context.Produtos.FindAsync(produtoId);
                if (produtoNovo != null)
                {
                    clienteBanco.ProdutosFavoritos.Add(produtoNovo);
                }

                _context.Update(clienteBanco);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(cliente.Id))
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
        return View(cliente);
    }

    // GET: CLIENTE/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    // POST: CLIENTE/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClienteExists(int? id)
    {
        return _context.Clientes.Any(e => e.Id == id);
    }
}