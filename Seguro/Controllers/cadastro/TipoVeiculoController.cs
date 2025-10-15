using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.cadastro;


namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoVeiculoController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public TipoVeiculoController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<TipoVeiculo>>> Get()
        {
            return Ok(await _context.TIPOVEICULO
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<TipoVeiculo>>> GetAllAtivo()
        {
            return Ok(await _context.TIPOVEICULO
                .Where(p => p.Ativo)
                //.Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoVeiculo>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.TIPOVEICULO
                //.Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<TipoVeiculo>> Add(TipoVeiculo dado)
        {
            if (dado is null)
                return BadRequest();

            dado.CodigoChar = dado.CodigoChar.ToUpper();

            _context.TIPOVEICULO.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, TipoVeiculo dado)
        {
            var _item = await _context.TIPOVEICULO.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome = dado.Nome;
            _item.Codigoi4pro = dado.Codigoi4pro;
            _item.CodigoChar = dado.CodigoChar.ToUpper();

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.TIPOVEICULO.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Ativo = !_item.Ativo;
            /*
            if (_tipo.Ativo)
            {
                _tipo.DataExclusao = DateTime.Now;
            }
            else
            {
                _tipo.DataExclusao = null;
            }
            */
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
