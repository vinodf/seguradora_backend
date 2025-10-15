using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.parametro;

namespace Seguro.Controllers.parametro
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculoVersaoController : ControllerBase
    {
        private readonly SeguradoraDbContext _context;

        public CalculoVersaoController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<CalculoVersao>>> Get()
        {
            return Ok(await _context.CALCULOVERSAO
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<CalculoVersao>>> GetAllAtivo()
        {
            return Ok(await _context.CALCULOVERSAO
                .Where(p => p.Ativo)
                //.Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CalculoVersao>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.CALCULOVERSAO
                //.Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<CalculoVersao>> Add(CalculoVersao dado)
        {
            if (dado is null)
                return BadRequest();

            _context.CALCULOVERSAO.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, CalculoVersao dado)
        {
            var _item = await _context.CALCULOVERSAO.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome = dado.Nome;
            _item.Descricao = dado.Descricao;
            _item.DescricaoInterna = dado.DescricaoInterna;
            _item.QtdDiasAplicacao = dado.QtdDiasAplicacao;
            _item.DataConferido = dado.DataConferido;
            _item.DataAlteracao = dado.DataAlteracao;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.CALCULOVERSAO.FindAsync(id);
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
