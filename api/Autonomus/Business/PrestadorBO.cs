using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Autonomus.Helper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace Autonomus.Business
{
    public class PrestadorBO
    {
        // 🔹 Inserir Prestador
        public decimal InserirPrestador(Prestador prestador)
        {
            using var contexto = new Context();

            var senhaCriptografada = Criptografia.Criptografar(prestador.SenhaPrestador);

            var isPostgres = contexto.Database.ProviderName?.Contains("Npgsql") == true;
            var connectionString = contexto.Database.GetConnectionString();

            DbConnection connection = isPostgres
                ? new NpgsqlConnection(connectionString)
                : new SqlConnection(connectionString);

            connection.Open();

            string sql = isPostgres
                ? @"
                    INSERT INTO ""public"".""prestador"" 
                    (nome_prestador, sobrenome_prestador, tel_prestador, email_prestador, genero_prestador, estado_prestador, avaliacao_prestador, senha_prestador)
                    VALUES (@NomePrestador, @SobrenomePrestador, @TelefonePrestador, @EmailPrestador, @GeneroPrestador, @EstadoPrestador, @AvaliacaoPrestador, @SenhaPrestador)
                    RETURNING id_prestador;"
                : @"
                    INSERT INTO Prestador 
                    (NomePrestador, SobrenomePrestador, TelPrestador, EmailPrestador, GeneroPrestador, EstadoPrestador, AvaliacaoPrestador, SenhaPrestador)
                    OUTPUT INSERTED.IdPrestador
                    VALUES (@NomePrestador, @SobrenomePrestador, @TelefonePrestador, @EmailPrestador, @GeneroPrestador, @EstadoPrestador, @AvaliacaoPrestador, @SenhaPrestador);";

            using var command = connection.CreateCommand();
            command.CommandText = sql;

            var p = command.CreateParameter(); p.ParameterName = "@NomePrestador"; p.Value = prestador.NomePrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@SobrenomePrestador"; p.Value = prestador.SobrenomePrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@TelefonePrestador"; p.Value = prestador.TelefonePrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@EmailPrestador"; p.Value = prestador.EmailPrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@GeneroPrestador"; p.Value = prestador.GeneroPrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@EstadoPrestador"; p.Value = prestador.EstadoPrestador ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@AvaliacaoPrestador"; p.Value = prestador.AvaliacaoPrestador; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@SenhaPrestador"; p.Value = senhaCriptografada ?? (object)DBNull.Value; command.Parameters.Add(p);

            var result = command.ExecuteScalar();
            return Convert.ToDecimal(result);
        }

        // 🔹 Obter todos os prestadores
        public List<Prestador> ObterPrestador()
        {
            using var contexto = new Context();
            return contexto.Prestador.AsNoTracking().ToList();
        }

        // 🔹 Obter prestador por ID
        public Prestador? ObterPrestadorPorId(int id)
        {
            using var contexto = new Context();
            return contexto.Prestador.FirstOrDefault(p => p.IdPrestador == id);
        }

        // 🔹 Atualizar prestador
        public void AtualizarPrestador(Prestador prestador)
        {
            using var contexto = new Context();
            contexto.Prestador.Update(prestador);
            contexto.SaveChanges();
        }

        // 🔹 Deletar prestador
        public void DeletarPrestador(int idPrestador)
        {
            using var contexto = new Context();
            var prestador = contexto.Prestador.FirstOrDefault(p => p.IdPrestador == idPrestador);
            if (prestador != null)
            {
                contexto.Prestador.Remove(prestador);
                contexto.SaveChanges();
            }
        }

        // 🔹 Filtrar por avaliação
        public List<Prestador> ObterPrestadorPorRating(decimal min, decimal max)
        {
            using var contexto = new Context();
            return contexto.Prestador
                .Where(p => p.AvaliacaoPrestador >= min && p.AvaliacaoPrestador <= max)
                .ToList();
        }

        // 🔹 Filtrar por nome
        public List<Prestador> FiltrarPrestadores(string? nomePrestador)
        {
            using var contexto = new Context();
            return contexto.Prestador
                .Where(p => string.IsNullOrEmpty(nomePrestador) || p.NomePrestador.Contains(nomePrestador))
                .ToList();
        }

        // 🔹 Filtrar por estado
        public List<Prestador> FiltrarPorEstado(string? estado)
        {
            using var contexto = new Context();
            return contexto.Prestador
                .Where(p => string.IsNullOrEmpty(estado) || p.EstadoPrestador == estado)
                .ToList();
        }
    }
}
