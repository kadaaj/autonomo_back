using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Autonomus.Entities
{
    [Table("Login", Schema = "public")]
    public class Login
    {
        [Key]
        [Column("IdUsuario")]
        public int IdUsuario { get; set; }

        [Column("Email")]
        public required string Email { get; set; }

        [Column("Senha")]
        public required string Senha { get; set; }

        [Column("Tipo")]
        public required string Tipo { get; set; } // "cliente" ou "prestador"
    }

    // 🔹 Modelo usado apenas para autenticação (Swagger → LoginRequest)
    public class LoginRequest
    {
        public required string Email { get; set; }
        public required string Senha { get; set; }
    }
}
