using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Autonomus.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgendaCliente",
                columns: table => new
                {
                    id_agenda_cliente = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: true),
                    diasemana = table.Column<int>(type: "integer", nullable: false),
                    horario = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgendaCliente", x => x.id_agenda_cliente);
                });

            migrationBuilder.CreateTable(
                name: "AgendaPrestador",
                columns: table => new
                {
                    id_agenda_prestador = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_prestador = table.Column<int>(type: "integer", nullable: true),
                    diasemana = table.Column<int>(type: "integer", nullable: false),
                    horario = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgendaPrestador", x => x.id_agenda_prestador);
                });

            migrationBuilder.CreateTable(
                name: "Chat",
                columns: table => new
                {
                    id_chat = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    texto_chat = table.Column<string>(type: "text", nullable: false),
                    data_envio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    id_cliente = table.Column<int>(type: "integer", nullable: true),
                    id_prestador = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chat", x => x.id_chat);
                });

            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    id_cliente = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_cliente = table.Column<string>(type: "text", nullable: false),
                    sobrenome_cliente = table.Column<string>(type: "text", nullable: false),
                    email_cliente = table.Column<string>(type: "text", nullable: false),
                    genero_cliente = table.Column<string>(type: "text", nullable: false),
                    estado_cliente = table.Column<string>(type: "text", nullable: false),
                    tel_cliente = table.Column<string>(type: "text", nullable: false),
                    senha_cliente = table.Column<string>(type: "text", nullable: false),
                    avaliacao_cliente = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.id_cliente);
                });

            migrationBuilder.CreateTable(
                name: "Login",
                columns: table => new
                {
                    Email = table.Column<string>(type: "text", nullable: false),
                    Senha = table.Column<string>(type: "text", nullable: false),
                    Tipo = table.Column<string>(type: "text", nullable: false),
                    IdUsuario = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Login", x => x.Email);
                });

            migrationBuilder.CreateTable(
                name: "NovoAbordagemPrestadorResultados",
                columns: table => new
                {
                    NovoIdPrestadorAbordagem = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoAbordagemPrestadorResultados", x => x.NovoIdPrestadorAbordagem);
                });

            migrationBuilder.CreateTable(
                name: "NovoAgendaClienteResultados",
                columns: table => new
                {
                    NovoIdAgendaCliente = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoAgendaClienteResultados", x => x.NovoIdAgendaCliente);
                });

            migrationBuilder.CreateTable(
                name: "NovoAgendaPrestadorResultados",
                columns: table => new
                {
                    NovoIdAgendaPrestador = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoAgendaPrestadorResultados", x => x.NovoIdAgendaPrestador);
                });

            migrationBuilder.CreateTable(
                name: "NovoChatResultados",
                columns: table => new
                {
                    NovoIdChat = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoChatResultados", x => x.NovoIdChat);
                });

            migrationBuilder.CreateTable(
                name: "NovoCliente",
                columns: table => new
                {
                    NovoIdCliente = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "NovoExperienciaPrestadorResultados",
                columns: table => new
                {
                    NovoIdPrestadorExperiencia = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoExperienciaPrestadorResultados", x => x.NovoIdPrestadorExperiencia);
                });

            migrationBuilder.CreateTable(
                name: "NovoHabilidadePrestadorResultados",
                columns: table => new
                {
                    NovoIdPrestadorHabilidade = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoHabilidadePrestadorResultados", x => x.NovoIdPrestadorHabilidade);
                });

            migrationBuilder.CreateTable(
                name: "NovoPrestador",
                columns: table => new
                {
                    NovoIdPrestador = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "NovoPublicacaoClienteResultados",
                columns: table => new
                {
                    NovoIdClientePublicacao = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoPublicacaoClienteResultados", x => x.NovoIdClientePublicacao);
                });

            migrationBuilder.CreateTable(
                name: "NovoPublicacaoPrestadorResultados",
                columns: table => new
                {
                    NovoIdPrestadorPublicacao = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoPublicacaoPrestadorResultados", x => x.NovoIdPrestadorPublicacao);
                });

            migrationBuilder.CreateTable(
                name: "NovoQualidadePrestadorResultados",
                columns: table => new
                {
                    NovoIdPrestadorQualidade = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoQualidadePrestadorResultados", x => x.NovoIdPrestadorQualidade);
                });

            migrationBuilder.CreateTable(
                name: "NovoSubcategoriaClienteResultados",
                columns: table => new
                {
                    NovoIdSubcategoriaCliente = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoSubcategoriaClienteResultados", x => x.NovoIdSubcategoriaCliente);
                });

            migrationBuilder.CreateTable(
                name: "NovoSubcategoriaPrestadorResultados",
                columns: table => new
                {
                    NovoIdSubcategoriaPrestador = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NovoSubcategoriaPrestadorResultados", x => x.NovoIdSubcategoriaPrestador);
                });

            migrationBuilder.CreateTable(
                name: "Prestador",
                columns: table => new
                {
                    id_prestador = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_prestador = table.Column<string>(type: "text", nullable: false),
                    sobrenome_prestador = table.Column<string>(type: "text", nullable: false),
                    email_prestador = table.Column<string>(type: "text", nullable: false),
                    genero_prestador = table.Column<string>(type: "text", nullable: false),
                    estado_prestador = table.Column<string>(type: "text", nullable: false),
                    tel_prestador = table.Column<string>(type: "text", nullable: false),
                    senha_prestador = table.Column<string>(type: "text", nullable: false),
                    avaliacao_prestador = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestador", x => x.id_prestador);
                });

            migrationBuilder.CreateTable(
                name: "publicacao_prestador_subcategoria",
                columns: table => new
                {
                    id_publicacao_prestador_subcategoria = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false),
                    subcategoria_prestador = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_publicacao_prestador_subcategoria", x => x.id_publicacao_prestador_subcategoria);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoCliente",
                columns: table => new
                {
                    id_publicacao_cliente = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_cliente = table.Column<int>(type: "integer", nullable: false),
                    categoria_cliente = table.Column<string>(type: "text", nullable: false),
                    descricao_publicacao_cliente = table.Column<string>(type: "text", nullable: false),
                    valor_cliente = table.Column<double>(type: "double precision", nullable: false),
                    forma_de_atendimento_cliente = table.Column<string>(type: "text", nullable: false),
                    data_publicacao_cliente = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoCliente", x => x.id_publicacao_cliente);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoClienteSubcategoria",
                columns: table => new
                {
                    id_publicacao_cliente_subcategoria = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_cliente = table.Column<int>(type: "integer", nullable: false),
                    subcategoria_cliente = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoClienteSubcategoria", x => x.id_publicacao_cliente_subcategoria);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoPrestador",
                columns: table => new
                {
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_prestador = table.Column<int>(type: "integer", nullable: false),
                    categoria_prestador = table.Column<string>(type: "text", nullable: false),
                    descricao_publicacao_prestador = table.Column<string>(type: "text", nullable: false),
                    valor_prestador = table.Column<double>(type: "double precision", nullable: false),
                    forma_de_atendimento_prestador = table.Column<string>(type: "text", nullable: false),
                    data_publicacao_prestador = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoPrestador", x => x.id_publicacao_prestador);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoPrestadorAbordagem",
                columns: table => new
                {
                    id_publicacao_prestador_abordagem = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false),
                    descricao_abordagem_prestador = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoPrestadorAbordagem", x => x.id_publicacao_prestador_abordagem);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoPrestadorExperiencias",
                columns: table => new
                {
                    id_publicacao_prestador_experiencias = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false),
                    descricao_experiencia_prestador = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoPrestadorExperiencias", x => x.id_publicacao_prestador_experiencias);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoPrestadorHabilidades",
                columns: table => new
                {
                    id_publicacao_prestador_habilidades = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false),
                    descricao_habilidade_prestador = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoPrestadorHabilidades", x => x.id_publicacao_prestador_habilidades);
                });

            migrationBuilder.CreateTable(
                name: "PublicacaoPrestadorQualidades",
                columns: table => new
                {
                    id_publicacao_prestador_qualidades = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_publicacao_prestador = table.Column<int>(type: "integer", nullable: false),
                    descricao_qualidade_prestador = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacaoPrestadorQualidades", x => x.id_publicacao_prestador_qualidades);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgendaCliente");

            migrationBuilder.DropTable(
                name: "AgendaPrestador");

            migrationBuilder.DropTable(
                name: "Chat");

            migrationBuilder.DropTable(
                name: "Cliente");

            migrationBuilder.DropTable(
                name: "Login");

            migrationBuilder.DropTable(
                name: "NovoAbordagemPrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoAgendaClienteResultados");

            migrationBuilder.DropTable(
                name: "NovoAgendaPrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoChatResultados");

            migrationBuilder.DropTable(
                name: "NovoCliente");

            migrationBuilder.DropTable(
                name: "NovoExperienciaPrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoHabilidadePrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoPrestador");

            migrationBuilder.DropTable(
                name: "NovoPublicacaoClienteResultados");

            migrationBuilder.DropTable(
                name: "NovoPublicacaoPrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoQualidadePrestadorResultados");

            migrationBuilder.DropTable(
                name: "NovoSubcategoriaClienteResultados");

            migrationBuilder.DropTable(
                name: "NovoSubcategoriaPrestadorResultados");

            migrationBuilder.DropTable(
                name: "Prestador");

            migrationBuilder.DropTable(
                name: "publicacao_prestador_subcategoria");

            migrationBuilder.DropTable(
                name: "PublicacaoCliente");

            migrationBuilder.DropTable(
                name: "PublicacaoClienteSubcategoria");

            migrationBuilder.DropTable(
                name: "PublicacaoPrestador");

            migrationBuilder.DropTable(
                name: "PublicacaoPrestadorAbordagem");

            migrationBuilder.DropTable(
                name: "PublicacaoPrestadorExperiencias");

            migrationBuilder.DropTable(
                name: "PublicacaoPrestadorHabilidades");

            migrationBuilder.DropTable(
                name: "PublicacaoPrestadorQualidades");
        }
    }
}
