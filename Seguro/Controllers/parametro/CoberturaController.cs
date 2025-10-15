using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.parametro;

namespace Seguro.Controllers.parametro
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoberturaController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public CoberturaController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cobertura>>> Get()
        {
            return Ok(await _context.COBERTURA
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Cobertura>>> GetAllAtivo()
        {
            return Ok(await _context.COBERTURA
                .Where(p => p.Ativo)
                //.Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cobertura>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.COBERTURA
                //.Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<Cobertura>> Add(Cobertura dado)
        {
            if (dado is null)
                return BadRequest();

            _context.COBERTURA.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Cobertura dado)
        {
            var _item = await _context.COBERTURA.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome = dado.Nome;
            _item.Servico = dado.Servico;
            _item.Ordem = dado.Ordem;
            _item.Visualiza = dado.Visualiza;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.COBERTURA.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Ativo = !_item.Ativo;
            
            if (_item.Ativo)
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
