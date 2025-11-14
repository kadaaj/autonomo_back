﻿using Autonomus.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Autonomus.ContextNameSpace
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var databaseType = config["DatabaseType"];
            var sqlConn = config.GetConnectionString("SqlServerConnection");
            var pgConn = config.GetConnectionString("PostgreConnection");

            if (databaseType == "SqlServer")
            {
                optionsBuilder.UseSqlServer(sqlConn);
            }
            else
            {
                optionsBuilder.UseNpgsql(pgConn);
            }
        }

        // ===== ENTIDADES PRINCIPAIS =====
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Prestador> Prestador { get; set; }
        public DbSet<Login> Login { get; set; }
        public DbSet<AgendaCliente> AgendaCliente { get; set; }
        public DbSet<AgendaPrestador> AgendaPrestador { get; set; }
        public DbSet<Chat> Chat { get; set; }
        public DbSet<PublicacaoCliente> PublicacaoCliente { get; set; }
        public DbSet<PublicacaoPrestador> PublicacaoPrestador { get; set; }

        // ===== ENTIDADES AUXILIARES =====
        public DbSet<PublicacaoClienteSubcategoria> PublicacaoClienteSubcategoria { get; set; }
        public DbSet<PublicacaoPrestadorSubcategoria> PublicacaoPrestadorSubcategoria { get; set; }
        public DbSet<PublicacaoPrestadorAbordagem> PublicacaoPrestadorAbordagem { get; set; }
        public DbSet<PublicacaoPrestadorExperiencia> PublicacaoPrestadorExperiencia { get; set; }
        public DbSet<PublicacaoPrestadorHabilidade> PublicacaoPrestadorHabilidade { get; set; }
        public DbSet<PublicacaoPrestadorQualidade> PublicacaoPrestadorQualidade { get; set; }

        // ===== RESULTADOS DE PROCEDURES =====
        public DbSet<NovoClienteResultado> NovoClienteResultado { get; set; }
        public DbSet<NovoAgendaClienteResultado> NovoAgendaClienteResultado { get; set; }
        public DbSet<NovoAgendaPrestadorResultado> NovoAgendaPrestadorResultado { get; set; }
        public DbSet<NovoChatResultado> NovoChatResultado { get; set; }
        public DbSet<NovoPublicacaoClienteResultado> NovoPublicacaoClienteResultado { get; set; }
        public DbSet<NovoPublicacaoPrestadorResultado> NovoPublicacaoPrestadorResultado { get; set; }
        public DbSet<NovoSubcategoriaClienteResultado> NovoSubcategoriaClienteResultado { get; set; }
        public DbSet<NovoSubcategoriaPrestadorResultado> NovoSubcategoriaPrestadorResultado { get; set; }
        public DbSet<NovoAbordagemPrestadorResultado> NovoAbordagemPrestadorResultado { get; set; }
        public DbSet<NovoExperienciaPrestadorResultado> NovoExperienciaPrestadorResultado { get; set; }
        public DbSet<NovoHabilidadePrestadorResultado> NovoHabilidadePrestadorResultado { get; set; }
        public DbSet<NovoQualidadePrestadorResultado> NovoQualidadePrestadorResultado { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== AJUSTE DE NOMES PARA SQL SERVER =====
            modelBuilder.Entity<Cliente>().ToTable("Cliente", "dbo");
            modelBuilder.Entity<Prestador>().ToTable("Prestador", "dbo");
            modelBuilder.Entity<Login>().ToTable("Login", "dbo");
            modelBuilder.Entity<AgendaCliente>().ToTable("AgendaCliente", "dbo");
            modelBuilder.Entity<AgendaPrestador>().ToTable("AgendaPrestador", "dbo");
            modelBuilder.Entity<Chat>().ToTable("Chat", "dbo");
            modelBuilder.Entity<PublicacaoCliente>().ToTable("PublicacaoCliente", "dbo");
            modelBuilder.Entity<PublicacaoPrestador>().ToTable("PublicacaoPrestador", "dbo");

            // ===== ENTIDADES SEM CHAVE (RESULTADOS DE STORED PROCEDURES) =====
            modelBuilder.Entity<NovoAbordagemPrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoAgendaClienteResultado>().HasNoKey();
            modelBuilder.Entity<NovoAgendaPrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoChatResultado>().HasNoKey();
            modelBuilder.Entity<NovoClienteResultado>().HasNoKey();
            modelBuilder.Entity<NovoPublicacaoClienteResultado>().HasNoKey();
            modelBuilder.Entity<NovoPublicacaoPrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoSubcategoriaClienteResultado>().HasNoKey();
            modelBuilder.Entity<NovoSubcategoriaPrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoExperienciaPrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoHabilidadePrestadorResultado>().HasNoKey();
            modelBuilder.Entity<NovoQualidadePrestadorResultado>().HasNoKey();

            // ===== ENTIDADES AUXILIARES SEM CHAVE =====
            modelBuilder.Entity<PublicacaoClienteSubcategoria>().HasNoKey();
            modelBuilder.Entity<PublicacaoPrestadorSubcategoria>().HasNoKey();
            modelBuilder.Entity<PublicacaoPrestadorAbordagem>().HasNoKey();
            modelBuilder.Entity<PublicacaoPrestadorExperiencia>().HasNoKey();
            modelBuilder.Entity<PublicacaoPrestadorHabilidade>().HasNoKey();
            modelBuilder.Entity<PublicacaoPrestadorQualidade>().HasNoKey();
        }
    }
}
