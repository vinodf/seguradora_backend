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
    public class EscritorioNegocioController : ControllerBase
    {

        private readonly SeguradoraDbContext _context;

        public EscritorioNegocioController(SeguradoraDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<EscritorioNegocio>>> Get()
        {
            return Ok(await _context.ESCRITORIONEGOCIO
                .Include(p => p.Usuarios)
                .Include(p => p.Cidade)
                .Include(p => p.Cidade.Estado)
                .Include(p => p.TipoEmpresa)
                .ToListAsync());
        }

        [HttpGet("ativos")]
        public async Task<ActionResult<List<EscritorioNegocio>>> GetAllAtivo()
        {
            return Ok(await _context.ESCRITORIONEGOCIO
                .Where(p => p.Ativo)
                .Include(p => p.Usuarios)
                .Include(p => p.Cidade)
                .Include(p => p.TipoEmpresa)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EscritorioNegocio>> GetById(int id)
        {
            //var _cidade = await _context.MODULO.FindAsync(id);
            var _escritorio = await _context.ESCRITORIONEGOCIO
                //.Include(p => p.NiveisAcessos)
                .Include(p => p.Usuarios)
                .Include(p => p.Cidade)
                .Include(p => p.Cidade.Estado)
                .Include(p => p.TipoEmpresa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (_escritorio == null)
                return NotFound();

            return Ok(_escritorio);
        }

        [HttpGet("{cnpj}/cnpj")]
        public async Task<ActionResult<EscritorioNegocio>> GetByCnpj(string cnpj)
        {
            string cnpjLimpo = cnpj.Replace(".", string.Empty)
                                .Replace("/", string.Empty)
                                .Replace("-", string.Empty)
                                .Replace(" ", string.Empty)
                                .Replace("%2F", string.Empty);

            var _escritorio = await _context.ESCRITORIONEGOCIO
                .FirstOrDefaultAsync(m => m.Cnpj == cnpjLimpo);
                
            if (_escritorio == null)
                return NotFound();

            return Ok(_escritorio);
        }

        [HttpPost]
        public async Task<ActionResult<EscritorioNegocio>> Add(EscritorioNegocio escritorio)
        {
            if (escritorio is null)
                return BadRequest();

            escritorio.Cnpj = escritorio.Cnpj?.Replace(".", string.Empty)
                                .Replace("/", string.Empty)
                                .Replace("-", string.Empty)
                                .Replace(" ", string.Empty)
                                .Replace("%2F", string.Empty);

            _context.ESCRITORIONEGOCIO.Add(escritorio);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = escritorio.Id }, escritorio);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, EscritorioNegocio escritorio)
        {
            var _escritorio = await _context.ESCRITORIONEGOCIO.FindAsync(id);
            if (_escritorio == null)
                return NotFound();

            _escritorio.Nome = escritorio.Nome;
            _escritorio.Susep = escritorio.Susep;
            _escritorio.SusepAntigo = escritorio.SusepAntigo;
            _escritorio.Email = escritorio.Email;
            _escritorio.Telefone = escritorio.Telefone;
            _escritorio.Cnpj = escritorio.Cnpj.Replace(".", string.Empty)
                                .Replace("/", string.Empty)
                                .Replace("-", string.Empty)
                                .Replace(" ", string.Empty)
                                .Replace("%2F", string.Empty);
            _escritorio.Cep = escritorio.Cep;
            _escritorio.Bairro = escritorio.Bairro;
            _escritorio.Endereco = escritorio.Endereco;
            _escritorio.Numero = escritorio.Numero;
            _escritorio.InscricaoMunicipal = escritorio.InscricaoMunicipal;
            _escritorio.CoCorretor = escritorio.CoCorretor;
            _escritorio.Sublicenciado = escritorio.Sublicenciado;
            _escritorio.Observacao = escritorio.Observacao;
            _escritorio.Complemento = escritorio.Complemento;
            _escritorio.Celular = escritorio.Celular;
            _escritorio.DescricaoReceita = escritorio.DescricaoReceita;
            _escritorio.MotivoStatus = escritorio.MotivoStatus;
            _escritorio.Duplicado = escritorio.Duplicado;
            _escritorio.Apelido = escritorio.Apelido;
            _escritorio.CidadeId = escritorio.CidadeId;
            _escritorio.TipoEmpresaId = escritorio.TipoEmpresaId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _escritorio = await _context.ESCRITORIONEGOCIO.FindAsync(id);
            if (_escritorio == null)
                return NotFound();

            _escritorio.Ativo = !_escritorio.Ativo;
            if (_escritorio.Ativo)
            {
                _escritorio.DataExclusao = DateTime.Now;
            }
            else
            {
                _escritorio.DataExclusao = null;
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
