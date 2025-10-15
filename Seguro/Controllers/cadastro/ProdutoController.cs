using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Seguro.Data;
using Seguro.Models.cadastro;
using Microsoft.EntityFrameworkCore;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public ProdutoController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Produto>>> Get()
        {
            return Ok(await _context.PRODUTO
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<Produto>>> GetAllAtivo()
        {
            return Ok(await _context.PRODUTO
                .Where(p => p.Ativo)
                //.Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.PRODUTO
                //.Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<Produto>> Add(Produto dado)
        {
            if (dado is null)
                return BadRequest();

            _context.PRODUTO.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Produto dado)
        {
            var _item = await _context.PRODUTO.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome  = dado.Nome;
            _item.Ordem = dado.Ordem;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.PRODUTO.FindAsync(id);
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
        //    var _cidade = await _context.MODULO.FindAsync(id);
        //    if (_cidade == null)
        //        return NotFound();

        //    _context.MODULO.Remove(_cidade);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

    }
}
