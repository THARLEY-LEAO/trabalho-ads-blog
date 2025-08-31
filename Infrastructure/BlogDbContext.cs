using Abstractions.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public class BlogDbContext(DbContextOptions<BlogDbContext> options, IConfiguration configuration) : DbContext(options), IUnitOfWork
{
    private readonly IConfiguration _configuration = configuration;

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<PostEntity> Posts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BlogDbContext).Assembly);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = _configuration[DefaultConstants.ConnectionStringBlog] ?? "";
        optionsBuilder.UseSqlServer(connectionString);
    }
    public async Task<bool> Commit()
    {
        return await base.SaveChangesAsync() > 0;
    }
    public bool HasUnsavedChanges()
    {
        return ChangeTracker.Entries().Any(e => e.State == EntityState.Added
                                                  || e.State == EntityState.Modified
                                                  || e.State == EntityState.Deleted);
    }
}

