using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.parametro;

namespace Seguro.Controllers.parametro
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculoFormulaController : ControllerBase
    {
        private readonly SeguradoraDbContext _context;

        public CalculoFormulaController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CalculoFormula>>> Get()
        {
            return Ok(await _context.CALCULOFORMULA
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<CalculoFormula>>> GetAllAtivo()
        {
            return Ok(await _context.CALCULOFORMULA
                .Where(p => p.Ativo)
                //.Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CalculoFormula>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.CALCULOFORMULA
                //.Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<CalculoFormula>> Add(CalculoFormula dado)
        {
            if (dado is null)
                return BadRequest();

            _context.CALCULOFORMULA.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, CalculoFormula dado)
        {
            var _item = await _context.CALCULOFORMULA.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Formula = dado.Formula;
            _item.Tipo = dado.Tipo;
            _item.CoberturaId = dado.CoberturaId;
            _item.ModalidadeId = dado.ModalidadeId;
            _item.CalculoVersaoId = dado.CalculoVersaoId;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.CALCULOFORMULA.FindAsync(id);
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
        //    var _cidade = await _context.CALCULOFORMULA.FindAsync(id);
        //    if (_cidade == null)
        //        return NotFound();

        //    _context.MODULO.Remove(_cidade);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
