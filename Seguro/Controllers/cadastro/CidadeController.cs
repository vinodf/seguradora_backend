using Seguro.Data;
using Seguro.Models.administrador;
using Seguro.Models.cadastro;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class CidadeController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public CidadeController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cidade>>> Get()
        {
            return Ok(await _context.CIDADE
                //.Include(p => p.NiveisAcessos)
                .Include(p => p.Estado)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cidade>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _cidade = await _context.CIDADE
                //.Include(p => p.NiveisAcessos)
                .Include(p => p.Estado)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_cidade == null)
                return NotFound();

            return Ok(_cidade);
        }

        [HttpGet("estado/{id}")]
        public async Task<ActionResult<Cidade>> GetAllByEstado(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _cidade = await _context.CIDADE
                //.Include(p => p.NiveisAcessos)
                .Include(p => p.Estado)
                .Where(p => p.EstadoId == id)
                .ToListAsync();
            if (_cidade == null)
                return NotFound();

            return Ok(_cidade);
        }

        [HttpPost]
        public async Task<ActionResult<Cidade>> Add(Cidade _cidade)
        {
            if (_cidade is null)
                return BadRequest();

            _context.CIDADE.Add(_cidade);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _cidade.Id }, _cidade);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Cidade cidade)
        {
            var _cidade = await _context.CIDADE.FindAsync(id);
            if (_cidade == null)
                return NotFound();

            _cidade.Nome = cidade.Nome;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /*
        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _cidade = await _context.CIDADE.FindAsync(id);
            if (_cidade == null)
                return NotFound();

            _cidade.Ativo = !_cidade.Ativo;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        */
        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    var _cidade = await _context.MODULO.FindAsync(id);
        //    if (_cidade == null)
        //        return NotFound();

        //    _context.MODULO.Remove(_cidade);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

    }
}
