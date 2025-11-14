using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Autonomus.Entities
{
    public class PublicacaoCliente
    {
        [Key]
        [Column("id_publicacao_cliente")]
        public int IdPublicacaoCliente { get; set; }

        [Column("id_cliente")]
        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        [Column("categoria_cliente")]
        public required string CategoriaPublicacaoCliente { get; set; }

        [Column("descricao_publicacao_cliente")]
        public required string DescricaoPublicacaoCliente { get; set; }

        [Column("valor_cliente")]
        public double ValorPublicacaoCliente { get; set; }

        [Column("forma_de_atendimento_cliente")]
        public required string FormaDeAtendimentoCliente { get; set; }

        [Column("data_publicacao_cliente")]
        public DateTime DataPublicacaoCliente { get; set; }
    }
}
