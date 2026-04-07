using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Locacao>>> Get()
        {
            var locacoes = await _context.Locacoes
                .Include(l => l.Cliente)
                .Include(l => l.Veiculo)
                .ToListAsync();

            return Ok(locacoes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Locacao>> GetById(int id)
        {
            var locacao = await _context.Locacoes
                .Include(l => l.Cliente)
                .Include(l => l.Veiculo)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (locacao == null)
                return NotFound();

            return Ok(locacao);
        }

        [HttpPost]
        public async Task<ActionResult<Locacao>> Post(Locacao locacao)
        {
            if (locacao.DataDevolucao <= locacao.DataRetirada)
                return BadRequest("A data de devolução deve ser maior que a data de retirada.");

            var cliente = await _context.Clientes.FindAsync(locacao.ClienteId);
            if (cliente == null)
                return BadRequest("Cliente não encontrado.");

            var veiculo = await _context.Veiculos.FindAsync(locacao.VeiculoId);
            if (veiculo == null)
                return BadRequest("Veículo não encontrado.");

            var agora = DateTime.Now;

            var veiculoOcupado = await _context.Locacoes.AnyAsync(l =>
                l.VeiculoId == locacao.VeiculoId &&
                agora >= l.DataRetirada &&
                agora <= l.DataDevolucao);

            if (veiculoOcupado)
                return BadRequest("Veículo indisponível no momento.");

            var totalDias = (locacao.DataDevolucao.Date - locacao.DataRetirada.Date).Days;

            if (totalDias <= 0)
                return BadRequest("A locação precisa ter pelo menos 1 dia.");

            locacao.ValorTotal = totalDias * veiculo.ValorDiaria;

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = locacao.Id }, locacao);
        }
    }
}