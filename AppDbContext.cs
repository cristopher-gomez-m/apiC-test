using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MiApiC.Models;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Define aquí tus tablas, por ejemplo:
    public DbSet<Usuario> Usuarios { get; set; }

}
