using Microsoft.EntityFrameworkCore;
using BasicAPI.Models;

namespace BasicAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserEntity> users => Set<UserEntity>();
}