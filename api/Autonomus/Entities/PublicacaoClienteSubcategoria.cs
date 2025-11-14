using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Autonomus.Entities
{
    public class PublicacaoClienteSubcategoria
    {
        [Key]
        [Column("id_publicacao_cliente_subcategoria")]
        public int IdPublicacaoClienteSubcategoria { get; set; }

        [Column("id_publicacao_cliente")]
        [ForeignKey("PublicacaoCliente")]
        public int IdPublicacaoCliente { get; set; }

        [Column("subcategoria_cliente")]
        public required string SubcategoriaCliente { get; set; }
    }
}
