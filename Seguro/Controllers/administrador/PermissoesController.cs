using Seguro.Data;
using Seguro.Models.administrador;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.Administrador
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissoesController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public PermissoesController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Permissao>>> Get()
        {
            return Ok(await _context.PERMISSAO
                .Include(p => p.Modulo)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Permissao>> GetById(int id)
        {
            //var _permissao= await _context.PERMISSAO.FindAsync(id);
            var _permissao = await _context.PERMISSAO.Include(p => p.Perfis).FirstOrDefaultAsync(p => p.Id == id);
            if (_permissao == null)
                return NotFound();

            return Ok(_permissao);
        }

        [HttpPost]
        public async Task<ActionResult<Permissao>> Add(Permissao _permissao)
        {
            if (_permissao is null)
                return BadRequest();

            _context.PERMISSAO.Add(_permissao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _permissao.Id }, _permissao);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Permissao permissao)
        {
            var _permissao = await _context.PERMISSAO.FindAsync(id);
            if (_permissao == null)
                return NotFound();

            _permissao.Nome = permissao.Nome;
            _permissao.ModuloId = permissao.ModuloId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _permissao = await _context.PERMISSAO.FindAsync(id);
            if (_permissao == null)
                return NotFound();

            _permissao.Ativo = !_permissao.Ativo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    var _permissao = await _context.PERMISSAO.FindAsync(id);
        //    if (_permissao == null)
        //        return NotFound();

        //    _context.PERMISSAO.Remove(_permissao);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

    }
}
