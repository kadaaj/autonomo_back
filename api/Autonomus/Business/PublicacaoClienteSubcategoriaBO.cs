using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Autonomus.Business
{
    public class PublicacaoClienteSubcategoriaBO
    {
        public List<PublicacaoClienteSubcategoria> ObterSubcategoriaCliente()
        {
            using var contexto = new Context();
            var resultado = contexto.PublicacaoClienteSubcategoria
                .FromSqlRaw("EXEC sp_ObterSubcategoriaCliente");

            return resultado.ToList();
        }

        public decimal InserirSubcategoriaCliente(PublicacaoClienteSubcategoria subcategoria)
        {
            using Context contexto = new Context();

            var parametros = new[]
            {
                new SqlParameter("@IdPublicacaoCliente", subcategoria.IdPublicacaoCliente),
                new SqlParameter("@SubcategoriaCliente", subcategoria.SubcategoriaCliente ?? (object)DBNull.Value)
            };

            var resultado = contexto
                .Set<NovoSubcategoriaClienteResultado>()
                .FromSqlRaw("EXEC sp_InserirSubcategoriaCliente @IdPublicacaoCliente, @SubcategoriaCliente", parametros)
                .AsEnumerable()
                .FirstOrDefault();

            return resultado?.NovoIdSubcategoriaCliente ?? 0;
        }

        public void DeletarSubcategoriaCliente(int IdSubcategoriaCliente)
        {
            using var contexto = new Context();
            var parametros = new[]
            {
                new SqlParameter("@IdSubcategoria", IdSubcategoriaCliente)
            };

            contexto.Database.ExecuteSqlRaw("EXEC dboDeletarSubcategoriaCliente @IdSubcategoria", parametros);
        }

    }
}
