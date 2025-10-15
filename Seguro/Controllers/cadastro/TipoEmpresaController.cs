using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.Models.administrador;
using Seguro.Models.cadastro;


namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoEmpresaController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public TipoEmpresaController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<TipoEmpresa>>> Get()
        {
            return Ok(await _context.TIPOEMPRESA
                .Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<TipoEmpresa>>> GetAllAtivo()
        {
            return Ok(await _context.TIPOEMPRESA
                .Where(p => p.Ativo)
                .Include(p => p.EscritoriosNegocio)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TipoEmpresa>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _tipo = await _context.TIPOEMPRESA
                .Include(p => p.EscritoriosNegocio)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_tipo == null)
                return NotFound();

            return Ok(_tipo);
        }

        [HttpPost]
        public async Task<ActionResult<TipoEmpresa>> Add(TipoEmpresa tipo)
        {
            if (tipo is null)
                return BadRequest();

            _context.TIPOEMPRESA.Add(tipo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = tipo.Id }, tipo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, TipoEmpresa tipo)
        {
            var _tipo = await _context.TIPOEMPRESA.FindAsync(id);
            if (_tipo == null)
                return NotFound();

            _tipo.Nome = tipo.Nome;
            
        await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _tipo = await _context.TIPOEMPRESA.FindAsync(id);
            if (_tipo == null)
                return NotFound();

            _tipo.Ativo = !_tipo.Ativo;
            if (!_tipo.Ativo)
            {
                _tipo.DataExclusao = DateTime.Now;
            }
            else
            {
                _tipo.DataExclusao = null;
            }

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
