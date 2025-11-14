namespace Autonomus.Entities
{
    // Retornos de Procedures de inserção e atualização

    public class NovoClienteResultado
    {
        public decimal NovoIdCliente { get; set; }
        public decimal NovoIdClientePublicacao { get; set; } // compatível com PublicacaoClienteBO
    }

    public class NovoAgendaClienteResultado
    {
        public decimal NovoIdAgendaCliente { get; set; }
    }

    public class NovoAgendaPrestadorResultado
    {
        public decimal NovoIdAgendaPrestador { get; set; }
    }

    public class NovoChatResultado
    {
        public decimal NovoIdChat { get; set; }
    }

    public class NovoPublicacaoClienteResultado
    {
        public decimal NovoIdClientePublicacao { get; set; }
    }

    public class NovoPublicacaoPrestadorResultado
    {
        public decimal NovoIdPrestadorPublicacao { get; set; }
    }

    public class NovoSubcategoriaClienteResultado
    {
        public decimal NovoIdSubcategoriaCliente { get; set; }
    }

    public class NovoSubcategoriaPrestadorResultado
    {
        public decimal NovoIdSubcategoriaPrestador { get; set; }
    }

    public class NovoAbordagemPrestadorResultado
    {
        public decimal NovoIdPrestadorAbordagem { get; set; }
    }

    public class NovoExperienciaPrestadorResultado
    {
        public decimal NovoIdPrestadorExperiencia { get; set; }
    }

    public class NovoHabilidadePrestadorResultado
    {
        public decimal NovoIdPrestadorHabilidade { get; set; }
    }

    public class NovoQualidadePrestadorResultado
    {
        public decimal NovoIdPrestadorQualidade { get; set; }
    }

    public class PublicacaoPrestadorExperiencia
    {
        public int IdPublicacaoPrestadorExperiencia { get; set; }
        public string? Descricao { get; set; }
    }

    public class PublicacaoPrestadorHabilidade
    {
        public int IdPublicacaoPrestadorHabilidade { get; set; }
        public string? NomeHabilidade { get; set; }
    }

    public class PublicacaoPrestadorQualidade
    {
        public int IdPublicacaoPrestadorQualidade { get; set; }
        public string? NomeQualidade { get; set; }
    }
}
