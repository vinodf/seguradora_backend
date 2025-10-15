using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Seguro.Data;
using Microsoft.EntityFrameworkCore;
using Seguro.Models.administrador;
using Seguro.Models.cadastro;

namespace Seguro.Controllers.cadastro
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrgaoReguladorController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public OrgaoReguladorController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrgaoRegulador>>> Get()
        {
            return Ok(await _context.ORGAOREGULADOR
                //.Include(u => u.Usuarios)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<OrgaoRegulador>>> GetAllAtivo()
        {
            return Ok(await _context.ORGAOREGULADOR
                .Where(p => p.Ativo)
                .ToListAsync());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<OrgaoRegulador>> GetById(int id)
        {
            var _item = await _context.ORGAOREGULADOR
                //.Include(p => p.Permissoes)
                //.Include(u => u.Usuarios)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (_item == null)
                return NotFound();

            return Ok(_item);
        }

        [HttpPost]
        public async Task<ActionResult<OrgaoRegulador>> Add(OrgaoRegulador dado)
        {
            if (dado is null)
                return BadRequest();

            _context.ORGAOREGULADOR.Add(dado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dado.Id }, dado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, OrgaoRegulador dado)
        {
            var _item = await _context.ORGAOREGULADOR.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Nome = dado.Nome;
            _item.Codigoi4pro = dado.Codigoi4pro;
            _item.LegislacaoId = dado.LegislacaoId;
            //_perfil.Permissoes.AddRange(perfil.Permissoes);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _item = await _context.ORGAOREGULADOR.FindAsync(id);
            if (_item == null)
                return NotFound();

            _item.Ativo = !_item.Ativo;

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
