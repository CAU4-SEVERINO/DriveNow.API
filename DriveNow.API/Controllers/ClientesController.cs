using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveNow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> Get()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Post([FromForm] Cliente cliente, IFormFile foto)
        {
            if (foto != null && foto.Length > 0)
            {
                var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(foto.FileName)}";
                var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/clientes");
                Directory.CreateDirectory(pasta);
                var caminho = Path.Combine(pasta, nomeArquivo);
                using var stream = new FileStream(caminho, FileMode.Create);
                await foto.CopyToAsync(stream);
                cliente.FotoClienteCaminho = $"/uploads/clientes/{nomeArquivo}";
            }

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, Cliente clienteAtualizado)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            clienteAtualizado.Cpf = new string(clienteAtualizado.Cpf.Where(char.IsDigit).ToArray());

            if (clienteAtualizado.Cpf.Length != 11)
                return BadRequest("CPF inválido. O CPF deve ter 11 dígitos.");

            var emailExiste = await _context.Clientes.AnyAsync(c => c.Email == clienteAtualizado.Email && c.Id != id);
            if (emailExiste)
                return BadRequest("E-mail já cadastrado.");

            var cpfExiste = await _context.Clientes.AnyAsync(c => c.Cpf == clienteAtualizado.Cpf && c.Id != id);
            if (cpfExiste)
                return BadRequest("CPF já cadastrado.");

            cliente.Nome = clienteAtualizado.Nome;
            cliente.Email = clienteAtualizado.Email;
            cliente.Cpf = clienteAtualizado.Cpf;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}