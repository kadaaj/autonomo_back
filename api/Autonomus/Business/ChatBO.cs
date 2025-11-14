using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Autonomus.Helper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Autonomus.Business
{
    public class ChatBO
    {

        public Chat? ObterChatPorId(int id)
        {
            Context contexto = new Context();
            var parametro = new SqlParameter("@IdChat", id);
            return contexto.Chat
                .FromSqlRaw("exec sp_SelecionarChatPorId @IdChat", parametro)
                .AsEnumerable()
                .FirstOrDefault();
        }

        public decimal InserirChat(Chat mensagem)
        {
            using Context contexto = new Context();

            var parametros = new[]
            {
                new SqlParameter("@TextoChat", mensagem.TextoChat ?? (object)DBNull.Value),
                new SqlParameter("@DataEnvio", mensagem.DataEnvio),
                new SqlParameter("@IdCliente", mensagem.IdCliente ?? (object)DBNull.Value),
                new SqlParameter("@IdPrestador", mensagem.IdPrestador ?? (object)DBNull.Value),
            };

            var resultado = contexto
                .Set<NovoChatResultado>()
                .FromSqlRaw(
                    "EXEC sp_InserirChat @TextoChat, @DataEnvio, @IdCliente, @IdPrestador",
                    parametros)
                .AsEnumerable()
                .FirstOrDefault();

            return resultado?.NovoIdChat ?? 0;
        }


        public void DeletarChat(int idChat)
        {
            var contexto = new Context();
            var parametros = new[]
            {
                new SqlParameter("@IdChat", idChat)
            };

            contexto.Database.ExecuteSqlRaw("EXEC sp_DeletarChat @IdChat", parametros);
        }

        public List<Chat> ObterChatsPorClienteId(int idCliente)
        {
            using Context contexto = new Context();
            return contexto.Chat
                           .Where(c => c.IdCliente == idCliente)
                           .OrderBy(c => c.DataEnvio)
                           .ToList();
        }

        public List<Chat> ObterChatsPorPrestadorId(int idPrestador)
        {
            using Context contexto = new Context();
            return contexto.Chat
                           .Where(c => c.IdPrestador == idPrestador)
                           .OrderBy(c => c.DataEnvio)
                           .ToList();
        }


        public List<Chat> ObterChatsPorClienteEPrestador(int idCliente, int idPrestador)
        {
            using Context contexto = new Context();
            return contexto.Chat
                           .AsNoTracking()
                           .Where(c => c.IdCliente == idCliente && c.IdPrestador == idPrestador)
                           .OrderBy(c => c.DataEnvio)
                           .ToList();
        }
    }
}
