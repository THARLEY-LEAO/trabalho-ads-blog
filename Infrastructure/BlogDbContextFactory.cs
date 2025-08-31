using Domain.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public class BlogDbContextFactory : IDesignTimeDbContextFactory<BlogDbContext>
{
    public BlogDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory()) 
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true) 
            .Build();

        // Configurando o DbContextOptions
        var optionsBuilder = new DbContextOptionsBuilder<BlogDbContext>();
        var connectionString = configuration[DefaultConstants.ConnectionStringBlog] ?? string.Empty;
        optionsBuilder.UseSqlServer(connectionString);

        // Passando o IConfiguration para o GymEFContext
        return new BlogDbContext(optionsBuilder.Options, configuration);
    }
}
