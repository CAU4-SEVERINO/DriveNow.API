using DriveNow.API.Data;
using DriveNow.API.Models;
using DriveNow.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgenciasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ViaCepService _viaCepService;

        public AgenciasController(AppDbContext context, ViaCepService viaCepService)
        {
            _context = context;
            _viaCepService = viaCepService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agencia>>> Get()
        {
            var agencias = await _context.Agencias.ToListAsync();
            return Ok(agencias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Agencia>> GetById(int id)
        {
            var agencia = await _context.Agencias.FindAsync(id);

            if (agencia == null)
                return NotFound();

            return Ok(agencia);
        }

        [HttpPost]
        public async Task<ActionResult<Agencia>> Post(Agencia agencia)
        {
            agencia.Cep = new string(agencia.Cep.Where(char.IsDigit).ToArray());

            var endereco = await _viaCepService.BuscarCepAsync(agencia.Cep);

            if (endereco == null || endereco.Erro)
                return BadRequest("CEP inválido ou não encontrado.");

            agencia.Logradouro = endereco.Logradouro;
            agencia.Bairro = endereco.Bairro;
            agencia.Localidade = endereco.Localidade;
            agencia.Uf = endereco.Uf;

            _context.Agencias.Add(agencia);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = agencia.Id }, agencia);
        }
    }
}