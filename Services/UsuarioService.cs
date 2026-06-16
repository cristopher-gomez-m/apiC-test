using MiApiC.Models;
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

        public async Task<Usuario> Store(Usuario usuario)
        {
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