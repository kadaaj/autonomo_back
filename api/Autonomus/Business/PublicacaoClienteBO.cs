using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Autonomus.Business
{
    public class PublicacaoClienteBO
    {
        public List<PublicacaoCliente> ObterPublicacaoCliente()
        {
            using var contexto = new Context();
            var resultado = contexto.Set<PublicacaoCliente>()
                .FromSqlRaw("EXEC sp_ObterPublicacaoCliente");

            return resultado.ToList();
        }

        public decimal InserirPublicacaoCliente(PublicacaoCliente publicacao)
        {
            using Context contexto = new Context();

            var parametros = new[]
            {
                new SqlParameter("@IdCliente", publicacao.IdCliente),
                new SqlParameter("@CategoriaCliente", publicacao.CategoriaPublicacaoCliente ?? (object)DBNull.Value),
                new SqlParameter("@DescricaoPublicacaoCliente", publicacao.DescricaoPublicacaoCliente ?? (object)DBNull.Value),
                new SqlParameter("@ValorCliente", publicacao.ValorPublicacaoCliente),
                new SqlParameter("@FormaDeAtendimentoCliente", publicacao.FormaDeAtendimentoCliente ?? (object)DBNull.Value),
                new SqlParameter("@DataPublicacaoCliente", publicacao.DataPublicacaoCliente)
            };

            var resultado = contexto
                .Set<NovoPublicacaoClienteResultado>()
                .FromSqlRaw("EXEC sp_InserirPublicacaoCliente @IdCliente, @CategoriaCliente, @DescricaoPublicacaoCliente, @ValorCliente, @FormaDeAtendimentoCliente, @DataPublicacaoCliente", parametros)
                .AsEnumerable()
                .FirstOrDefault();

            return resultado?.NovoIdClientePublicacao ?? 0;
        }

        public void DeletarPublicacaoClienteRelacoes(PublicacaoCliente publicacao)
        {
            using Context contexto = new Context();
            var parametros = new[]
            {
                new SqlParameter("@IdPublicacaoCliente", publicacao.IdPublicacaoCliente),
            };

            contexto.Database.ExecuteSqlRaw(
                "EXEC sp_DeletaRelacionamentosPublicacaoCliente @IdPublicacaoCliente",
                parametros
            );
        }

        public void AtualizarPublicacaoCliente(PublicacaoCliente publicacao)
        {
            using Context contexto = new Context();
            var parametros = new[]
            {
                new SqlParameter("@IdPublicacaoCliente", publicacao.IdPublicacaoCliente),
                new SqlParameter("@CategoriaCliente", publicacao.CategoriaPublicacaoCliente ?? (object)DBNull.Value),
                new SqlParameter("@DescricaoPublicacaoCliente", publicacao.DescricaoPublicacaoCliente ?? (object)DBNull.Value),
                new SqlParameter("@ValorCliente", publicacao.ValorPublicacaoCliente),
                new SqlParameter("@FormaDeAtendimentoCliente", publicacao.FormaDeAtendimentoCliente ?? (object)DBNull.Value)
            };

            contexto.Database.ExecuteSqlRaw(
                "EXEC sp_UpdatePublicacaoPrestador @IdPublicacaoCliente, @CategoriaCliente, @DescricaoPublicacaoCliente, @ValorCliente, @FormaDeAtendimentoCliente",
                parametros
            );
        }

        public void DeletarPublicacaoCliente(int IdPublicacaoCliente)
        {
            var contexto = new Context();
            var parametros = new[]
            {
                new SqlParameter("@IdPublicacaoCliente", IdPublicacaoCliente)
            };

            contexto.Database.ExecuteSqlRaw("EXEC dboDeletarPublicacaoCliente @IdPublicacaoCliente", parametros);
        }
    }
}
