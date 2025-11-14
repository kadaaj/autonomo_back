using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Autonomus.Entities
{
    public class Chat
    {
        [Key]
        [Column("id_chat")]
        public int IdChat { get; set; }

        [Column("texto_chat")]
        public string TextoChat { get; set; } = string.Empty;

        [Column("data_envio")]
        [Required]
        public DateTime DataEnvio { get; set; }

        [Column("id_cliente")]
        public int? IdCliente { get; set; }

        [Column("id_prestador")]
        public int? IdPrestador { get; set; }
    }
}
