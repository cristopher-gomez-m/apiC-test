namespace MiApiC.DTO
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";

        public DateTime ExpiresAt { get; set; }

        public AuthUsuarioDto Usuario { get; set; } = new();
    }

    public class AuthUsuarioDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}