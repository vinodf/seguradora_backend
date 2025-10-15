using Seguro.Data;
using Seguro.Models.administrador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.Administrador
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulosController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public ModulosController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Modulo>>> Get()
        {
            return Ok(await _context.MODULO
                .Include(p => p.Permissoes)
                .Include(p => p.ModuloPai)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Modulo>>> GetAllAtivo()
        {
            return Ok(await _context.MODULO
                .Where(p => p.Ativo)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Modulo>> GetById(int id)
        {
            //var _modulo = await _context.MODULO.FindAsync(id);
            var _modulo = await _context.MODULO
                .Include(p => p.ModuloPai)
                .Include(p => p.Permissoes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_modulo == null)
                return NotFound();

            return Ok(_modulo);
        }

        [HttpGet("{id}/usuario")]
        public async Task<ActionResult<Modulo>> GetNoId(int id)
        {
            //var _modulo = await _context.MODULO.FindAsync(id);
            var _modulo = await _context.MODULO
                .Include(p => p.ModuloPai)
                .Include(p => p.Permissoes)
                .Where(p => p.Ativo)
                .FirstOrDefaultAsync(m => m.Id != id);
            if (_modulo == null)
                return NotFound();

            return Ok(_modulo);
        }

        [HttpPost]
        public async Task<ActionResult<Modulo>> Add(Modulo _modulo)
        {
            if (_modulo is null)
                return BadRequest();

            _context.MODULO.Add(_modulo);
             await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _modulo.Id }, _modulo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Modulo modulo)
        {
            var _modulo = await _context.MODULO.FindAsync(id);
            
            if (_modulo == null)
                return NotFound();

            _modulo.Nome = modulo.Nome;
            _modulo.ModuloPaiId = modulo.ModuloPaiId;
            _modulo.Grupo = modulo.Grupo;
            _modulo.Icone = modulo.Icone;
            _modulo.URL = modulo.URL;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _modulo = await _context.MODULO.FindAsync(id);
            if (_modulo == null)
                return NotFound();

            _modulo.Ativo = !_modulo.Ativo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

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
