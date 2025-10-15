using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seguro.Data;
using Seguro.infra;
using Seguro.Models.administrador;
using Seguro.Models.cadastro;
using System.Security.Cryptography;
using System.Text;

namespace Seguro.Controllers.Administrador
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly SeguradoraDbContext _context;
        private readonly MailService _mailService;

        public UsuariosController(SeguradoraDbContext context, MailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }


        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> Get()
        {
            //return Ok(await _context.USUARIO.ToListAsync());
            return Ok(await _context.USUARIO
                .Include(p => p.Perfil)
                .Include(p => p.EscritorioNegocio)
                .ToListAsync());
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetById(int id)
        {
            //var _usuario = await _context.USUARIO.FindAsync(id);
            var _usuario = await _context.USUARIO
                .Include(p => p.Perfil)
                .Include(p => p.EscritorioNegocio)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (_usuario == null)
                return NotFound();

            return Ok(_usuario);
        }

        [HttpGet("{email}/email")]
        public async Task<ActionResult<Usuario>> GetByEmail(string email)
        {
            //var _usuario = await _context.USUARIO.FindAsync(id);
            var _usuario = await _context.USUARIO
                .Include(p => p.Perfil)
                .Include(p => p.EscritorioNegocio)
                .FirstOrDefaultAsync(i => i.Email == email);
            if (_usuario == null)
                //return NotFound();
                return null;

            ;

            return Ok(_usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> Add(Usuario _usuario)
        {
            if (_usuario is null)
                return BadRequest();

            DateTime dataAtual = DateTime.Now;
            int anoAtual = dataAtual.Year;
            string? password = "livonius" + anoAtual;

            byte[] salt = RandomNumberGenerator.GetBytes(128 / 8);
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password!,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 100000,
                numBytesRequested: 256 / 8));
            
            _usuario.Senha = hashed;
            
            _context.USUARIO.Add(_usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = _usuario.Id }, _usuario);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Usuario usuario)
        {
            var _usuario = await _context.USUARIO.FindAsync(id);
            //var _perfil = await _context.PERFIL.FindAsync(usuario.PerfilId);
            //var _escritorio = await _context.ESCRITORIONEGOCIO.FindAsync(usuario.EscritorioNegocioId);
            if (_usuario == null)
                return NotFound();

            _usuario.Email = usuario.Email;
            _usuario.Nome = usuario.Nome;
            _usuario.Apelido = usuario.Apelido;
            //_usuario.Perfil = _perfil;
            _usuario.PerfilId = usuario.PerfilId;
            _usuario.EscritorioNegocioId = usuario.EscritorioNegocioId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        //[Route("status")]
        public async Task<ActionResult> UpdateStatus(int id)
        {
            var _usuario = await _context.USUARIO.FindAsync(id);
            if (_usuario == null)
                return NotFound();

            _usuario.Ativo = !_usuario.Ativo;
            
            if (_usuario.Ativo)
            {
                _usuario.DataExclusao = DateTime.Now;
            }
            else
            {
                _usuario.DataExclusao = null;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        //[HttpDelete("{id}")]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    var _usuario = await _context.USUARIO.FindAsync(id);
        //    if (_usuario == null)
        //        return NotFound();

        //    _context.USUARIO.Remove(_usuario);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        
        [HttpGet("send-test-email")]
        public async Task<IActionResult> EnviarEmailTeste()
        {
            await _mailService.SendMail("vinodf@gmail.com", "Assunto de Teste", "Este é o corpo do email de teste.");
            return Ok("Email de teste enviado com sucesso!");
        }

    }
}
