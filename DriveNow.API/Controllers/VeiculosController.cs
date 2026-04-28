using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VeiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VeiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> Get()
        {
            var veiculos = await _context.Veiculos
                .Include(v => v.Agencia)
                .ToListAsync();

            return Ok(veiculos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Veiculo>> GetById(int id)
        {
            var veiculo = await _context.Veiculos
                .Include(v => v.Agencia)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veiculo == null)
                return NotFound();

            return Ok(veiculo);
        }

        [HttpPost]
        public async Task<ActionResult<Veiculo>> Post([FromForm] Veiculo veiculo, IFormFile foto)
        {
            if (foto != null && foto.Length > 0)
            {
                var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(foto.FileName)}";
                var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/veiculos");

                Directory.CreateDirectory(pasta);

                var caminho = Path.Combine(pasta, nomeArquivo);

                using var stream = new FileStream(caminho, FileMode.Create);
                await foto.CopyToAsync(stream);

                veiculo.FotoVeiculoCaminho = $"/uploads/veiculos/{nomeArquivo}";
            }

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = veiculo.Id }, veiculo);
        }
    }
}