using Seguro.Data;
using Seguro.Models.administrador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.Administrador
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfisController : ControllerBase
    {
        private readonly SeguradoraDbContext _context;

        public PerfisController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Perfil>>> Get()
        {
            return Ok(await _context.PERFIL
                //.Include(u => u.Usuarios)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Perfil>>> GetAllAtivo()
        {
            return Ok(await _context.PERFIL
                .Where(p => p.Ativo)
                .ToListAsync());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Perfil>> GetById(int id)
        {
            //var _perfil = await _context.PERFIL.FindAsync(id);
            var _perfil = await _context.PERFIL
                //.Include(p => p.Permissoes)
                .Include(u => u.Usuarios).FirstOrDefaultAsync(p => p.Id == id);
            if (_perfil == null)
                return NotFound();

            return Ok(_perfil);
        }

        [HttpPost]
        public async Task<ActionResult<Perfil>> Add(Perfil _perfil)
        {
            if (_perfil is null)
                return BadRequest();

            _context.PERFIL.Add(_perfil);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _perfil.Id }, _perfil);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Perfil perfil)
        {
            var _perfil = await _context.PERFIL.FindAsync(id);
            if (_perfil == null)
                return NotFound();

            _perfil.Nome = perfil.Nome;
            _perfil.Interno = perfil.Interno;
            //_perfil.Permissoes.AddRange(perfil.Permissoes);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _perfil = await _context.PERFIL.FindAsync(id);
            if (_perfil == null)
                return NotFound();

            _perfil.Ativo = !_perfil.Ativo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/interno")]
        public async Task<ActionResult> UpdateInterno(int id)
        {
            var _perfil = await _context.PERFIL.FindAsync(id);
            if (_perfil == null)
                return NotFound();

            _perfil.Interno = !_perfil.Interno;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    var _perfil = await _context.PERFIL.FindAsync(id);
        //    if (_perfil == null)
        //        return NotFound();

        //    _context.PERFIL.Remove(_perfil);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
