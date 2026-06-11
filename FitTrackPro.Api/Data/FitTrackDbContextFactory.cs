using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace FitTrackPro.Api.Data
{
    // Esta classe é ativada APENAS quando você roda comandos "dotnet ef" no terminal
    public class FitTrackDbContextFactory : IDesignTimeDbContextFactory<FitTrackDbContext>
    {
        public FitTrackDbContext CreateDbContext(string[] args)
        {
            // Busca a string de conexão direto do appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<FitTrackDbContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            builder.UseSqlServer(connectionString);

            return new FitTrackDbContext(builder.Options);
        }
    }
}