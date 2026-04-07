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
        public async Task<ActionResult<Veiculo>> Post(Veiculo veiculo)
        {
            veiculo.Placa = veiculo.Placa.ToUpper();

            var placaExiste = await _context.Veiculos.AnyAsync(v => v.Placa == veiculo.Placa);
            if (placaExiste)
                return BadRequest("Placa já cadastrada.");

            var agenciaExiste = await _context.Agencias.AnyAsync(a => a.Id == veiculo.AgenciaId);
            if (!agenciaExiste)
                return BadRequest("Agência não encontrada.");

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = veiculo.Id }, veiculo);
        }
    }
}