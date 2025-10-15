using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.parametro;

namespace Seguro.Controllers.parametro
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgravoController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public AgravoController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Agravo>>> Get()
        {
            return Ok(await _context.AGRAVO
                .Include(p => p.CalculoVersao)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Agravo>>> GetAllAtivo()
        {
            return Ok(await _context.AGRAVO
                .Where(p => p.Ativo)
                .Include(p => p.CalculoVersao)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Agravo>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.AGRAVO
                .Include(p => p.CalculoVersao)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<Agravo>> Add(Agravo dado)
        {
            if (dado is null)
                return BadRequest();

            _context.AGRAVO.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Agravo dado)
        {
            var _item = await _context.AGRAVO.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Ano = dado.Ano;
            _item.Aumento = dado.Aumento;
            _item.Percentual = dado.Percentual;
            _item.Observacao = dado.Observacao;
            _item.Inflacao = dado.Inflacao;
            _item.Ipca = dado.Ipca;
            _item.AgravoItens = dado.AgravoItens;
            _item.QtdItensDe = dado.QtdItensDe;
            _item.QtdItensAte = dado.QtdItensAte;
            _item.AgravoItensDm = dado.AgravoItensDm;
            _item.QtdItensDeDm = dado.QtdItensDeDm;
            _item.QtdItensAteDm = dado.QtdItensAteDm;
            _item.AnttCol = dado.AnttCol;
            _item.CalculoVersaoId = dado.CalculoVersaoId;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.AGRAVO.FindAsync(id);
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
