using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.cadastro;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public StatusController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Status>>> Get()
        {
            return Ok(await _context.STATUS
                .Include(p => p.Modulo)
                .Include(p => p.Perfis)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Status>>> GetAllAtivo()
        {
            return Ok(await _context.STATUS
                .Where(p => p.Ativo)
                .Include(p => p.Modulo)
                .Include(p => p.Perfis)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Status>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.STATUS
                .Include(p => p.Modulo)
                .Include(p => p.Perfis)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<Status>> Add(Status dado)
        {
            if (dado is null)
                return BadRequest();

            _context.STATUS.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Status dado)
        {
            var _item = await _context.STATUS.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome = dado.Nome;
            _item.ModuloId = dado.ModuloId;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.STATUS.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Ativo = !_item.Ativo;
            
            if (!_item.Ativo)
            {
                _item.DataExclusao = DateTime.Now;
            }
            else
            {
                _item.DataExclusao = null;
            }
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    var _cidade = await _context.TIPOVEICULO.FindAsync(id);
        //    if (_cidade == null)
        //        return NotFound();

        //    _context.MODULO.Remove(_cidade);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

    }
}
