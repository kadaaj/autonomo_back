using Autonomus.ContextNameSpace;
using Autonomus.Entities;
using Autonomus.Helper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace Autonomus.Business
{
    public class LoginBO
    {
        // 🔹 Inserir Login (PostgreSQL + SQL Server)
        public decimal InserirLogin(Login login)
        {
            using var contexto = new Context();

            // Criptografa a senha antes de salvar
            var senhaCriptografada = Criptografia.Criptografar(login.Senha);

            var isPostgres = contexto.Database.ProviderName?.Contains("Npgsql") == true;
            var connectionString = contexto.Database.GetConnectionString();

            DbConnection connection = isPostgres
                ? new NpgsqlConnection(connectionString)
                : new SqlConnection(connectionString);

            connection.Open();

            string sql = isPostgres
                ? @"INSERT INTO ""Login"" (""Email"", ""Senha"", ""Tipo"") 
                    VALUES (@Email, @Senha, @Tipo)
                    RETURNING ""IdUsuario"";"
                : @"INSERT INTO Login (Email, Senha, Tipo)
                    OUTPUT INSERTED.IdUsuario
                    VALUES (@Email, @Senha, @Tipo);";

            using var command = connection.CreateCommand();
            command.CommandText = sql;

            if (isPostgres)
            {
                var npgCommand = (NpgsqlCommand)command;
                npgCommand.Parameters.AddWithValue("@Email", login.Email ?? (object)DBNull.Value);
                npgCommand.Parameters.AddWithValue("@Senha", senhaCriptografada ?? (object)DBNull.Value);
                npgCommand.Parameters.AddWithValue("@Tipo", login.Tipo ?? (object)DBNull.Value);
            }
            else
            {
                var sqlCommand = (SqlCommand)command;
                sqlCommand.Parameters.AddWithValue("@Email", login.Email ?? (object)DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@Senha", senhaCriptografada ?? (object)DBNull.Value);
                sqlCommand.Parameters.AddWithValue("@Tipo", login.Tipo ?? (object)DBNull.Value);
            }

            var result = command.ExecuteScalar();
            return Convert.ToDecimal(result);
        }

        // 🔹 Autenticar Login (compatível com PostgreSQL)
        public Login? EfetuarLogin(string email, string senha, string? tipo)
        {
            using var contexto = new Context();

            var senhaCriptografada = Criptografia.Criptografar(senha);

            // ✅ Query segura, compatível com nomes de colunas maiúsculos
            var usuario = contexto.Login
                .FromSqlInterpolated($@"
                    SELECT * 
                    FROM ""Login""
                    WHERE ""Email"" = {email}
                      AND ""Senha"" = {senhaCriptografada}
                      AND (""Tipo"" = {tipo} OR {tipo} IS NULL)
                ")
                .AsNoTracking()
                .FirstOrDefault();

            return usuario;
        }

        // 🔹 Obter todos os logins
        public List<Login> ObterLogins()
        {
            using var contexto = new Context();
            return contexto.Login.AsNoTracking().ToList();
        }
    }
}
