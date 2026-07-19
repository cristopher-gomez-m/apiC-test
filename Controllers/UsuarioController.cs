using MiApiC.Models;
using MiApiC.Services;
using MiApiC.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MiApiC.Controllers
{
    [ApiController]
    [Route("api/usuario")]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<Usuario>>> GetUsuariosActivos()
        {
            var usuarios = await _usuarioService.GetUsuariosAsync();
            return Ok(usuarios);
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioResponseDto>> CreateUsuario([FromBody] StoreUsuarioDto request)
        {
            if (request == null)
            {
                return BadRequest("Usuario cannot be null");
            }

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Nombre) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Email, nombre y password son obligatorios");
            }

            var createdUsuario = await _usuarioService.Store(request);

            var response = new UsuarioResponseDto
            {
                Id = createdUsuario.Id,
                Email = createdUsuario.Email,
                Nombre = createdUsuario.Nombre,
                Status = createdUsuario.Status
            };

            return CreatedAtAction(
                nameof(GetUsuarioById),
                new { id = createdUsuario.Id },
                response
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuarioById(int id)
        {
            var usuario = await _usuarioService.FindByIdAsync(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

    }
}