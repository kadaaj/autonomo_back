using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Autonomus.Helper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace Autonomus.Business
{
    public class ClienteBO
    {
        // 🔹 Inserir Cliente
        public decimal InserirCliente(Cliente cliente)
        {
            using var contexto = new Context();

            var senhaCriptografada = Criptografia.Criptografar(cliente.SenhaCliente);

            var isPostgres = contexto.Database.ProviderName?.Contains("Npgsql") == true;
            var connectionString = contexto.Database.GetConnectionString();

            DbConnection connection = isPostgres
                ? new NpgsqlConnection(connectionString)
                : new SqlConnection(connectionString);

            connection.Open();

            // SQL adaptado para cada banco
string sql = isPostgres
    ? @"
        INSERT INTO ""public"".""Cliente"" 
        (nome_cliente, sobrenome_cliente, email_cliente, genero_cliente, estado_cliente, tel_cliente, senha_cliente, avaliacao_cliente)
        VALUES (@NomeCliente, @SobrenomeCliente, @EmailCliente, @GeneroCliente, @EstadoCliente, @TelCliente, @SenhaCliente, @AvaliacaoCliente)
        RETURNING id_cliente;"
    : @"
        INSERT INTO Cliente 
        (NomeCliente, SobrenomeCliente, EmailCliente, GeneroCliente, EstadoCliente, TelCliente, SenhaCliente, AvaliacaoCliente)
        OUTPUT INSERTED.IdCliente
        VALUES (@NomeCliente, @SobrenomeCliente, @EmailCliente, @GeneroCliente, @EstadoCliente, @TelCliente, @SenhaCliente, @AvaliacaoCliente);";


            using var command = connection.CreateCommand();
            command.CommandText = sql;

            // Parâmetros universais
            var p = command.CreateParameter(); p.ParameterName = "@NomeCliente"; p.Value = cliente.NomeCliente ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@SobrenomeCliente"; p.Value = cliente.SobrenomeCliente ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@EmailCliente"; p.Value = cliente.EmailCliente ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@GeneroCliente"; p.Value = cliente.GeneroCliente ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@EstadoCliente"; p.Value = cliente.EstadoCliente ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@TelCliente"; p.Value = cliente.TelefoneCliente ?? (object)DBNull.Value; command.Parameters.Add(p); // ✅ Corrigido aqui
            p = command.CreateParameter(); p.ParameterName = "@SenhaCliente"; p.Value = senhaCriptografada ?? (object)DBNull.Value; command.Parameters.Add(p);
            p = command.CreateParameter(); p.ParameterName = "@AvaliacaoCliente"; p.Value = cliente.AvaliacaoCliente; command.Parameters.Add(p);

            var result = command.ExecuteScalar();
            return Convert.ToDecimal(result);
        }

        // 🔹 Obter todos os clientes
        public List<Cliente> ObterClientes()
        {
            using var contexto = new Context();
            return contexto.Cliente.AsNoTracking().ToList();
        }

        // 🔹 Obter cliente por ID
        public Cliente? ObterClientePorId(int id)
        {
            using var contexto = new Context();
            return contexto.Cliente.FirstOrDefault(c => c.IdCliente == id);
        }

        // 🔹 Atualizar cliente
        public void AtualizarCliente(Cliente cliente)
        {
            using var contexto = new Context();
            contexto.Cliente.Update(cliente);
            contexto.SaveChanges();
        }

        // 🔹 Deletar cliente
        public void DeletarCliente(int idCliente)
        {
            using var contexto = new Context();
            var cliente = contexto.Cliente.FirstOrDefault(c => c.IdCliente == idCliente);
            if (cliente != null)
            {
                contexto.Cliente.Remove(cliente);
                contexto.SaveChanges();
            }
        }

        // 🔹 Filtrar por avaliação
        public List<Cliente> ObterClientesPorRating(decimal min, decimal max)
        {
            using var contexto = new Context();
            return contexto.Cliente
                .Where(c => c.AvaliacaoCliente >= min && c.AvaliacaoCliente <= max)
                .ToList();
        }

        // 🔹 Filtrar por nome
        public List<Cliente> FiltrarClientes(string? nomeCliente)
        {
            using var contexto = new Context();
            return contexto.Cliente
                .Where(c => string.IsNullOrEmpty(nomeCliente) || c.NomeCliente.Contains(nomeCliente))
                .ToList();
        }

        // 🔹 Filtrar por estado
        public List<Cliente> FiltrarPorEstado(string? estado)
        {
            using var contexto = new Context();
            return contexto.Cliente
                .Where(c => string.IsNullOrEmpty(estado) || c.EstadoCliente == estado)
                .ToList();
        }
    }
}
