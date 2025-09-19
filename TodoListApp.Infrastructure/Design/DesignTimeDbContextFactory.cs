using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TodoListApp.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Configuration;
namespace TodoListApp.Infrastructure.Design
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile(
                "appsettings.json",
                optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var cs = configuration.GetConnectionString("DefaultConnection")
                     ?? "Server=localhost;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;";

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(cs, sql => sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}
