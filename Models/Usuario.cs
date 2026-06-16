using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiApiC.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("email")]
        public string Email { get; set; } = string.Empty;
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("password")]
        [JsonIgnore]
        public string Password {get; set; }= string.Empty;
        [Column("status")]
        public char Status { get; set; } = 'A';
    }
}