using Seguro.Data;
using Seguro.Models.cadastro;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadoController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public EstadoController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Estado>>> Get()
        {
            return Ok(await _context.ESTADO
                //.Include(p => p.NiveisAcessos)
                .OrderBy(s => s.Nome)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Estado>> GetById(int id)
        {
            var _estado = await _context.ESTADO
                //.Include(p => p.NiveisAcessos)
                .OrderBy(s => s.Nome)
                .FirstOrDefaultAsync(m => m.Id == id)
                ;
            if (_estado == null)
                return NotFound();

            return Ok(_estado);
        }

        [HttpPost]
        public async Task<ActionResult<Estado>> Add(Estado _estado)
        {
            if (_estado is null)
                return BadRequest();

            _context.ESTADO.Add(_estado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _estado.Id }, _estado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Estado estado)
        {
            var _estado = await _context.ESTADO.FindAsync(id);
            if (_estado == null)
                return NotFound();

            _estado.Nome = estado.Nome;
            _estado.Sigla = estado.Sigla;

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
