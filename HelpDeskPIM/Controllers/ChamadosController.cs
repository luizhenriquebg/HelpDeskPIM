using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;



[Authorize]
public class ChamadosController : Controller
{
    private readonly ApplicationDbContext _context;
    public ChamadosController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var chamados = await _context.Chamados
                                     .Where(c => c.UsuarioId == userId)
                                     .OrderByDescending(c => c.DataAbertura)
                                     .ToListAsync();
        ViewData["UserName"] = User.FindFirstValue(ClaimTypes.Name);
        return View(chamados);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Chamado chamado)
    {
        if (ModelState.IsValid)
        {
            chamado.UsuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(chamado);
    }
}
