using MiApiC.Models;
using MiApiC.DTO;
using Microsoft.EntityFrameworkCore;

namespace MiApiC.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;
        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            return await _context.Usuarios
                         .Where(usuario => usuario.Status == 'A')
                        .ToListAsync();
        }

    
        public async Task<Usuario> Store(StoreUsuarioDto request)
        {
            var usuario = new Usuario
            {
                Email = request.Email,
                Nombre = request.Nombre,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Status = 'A'
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }

        public async Task<Usuario?> FindByIdAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }
    }
}