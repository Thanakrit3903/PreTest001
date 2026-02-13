using Microsoft.EntityFrameworkCore;
using Test01Backend.Models;

namespace Test01Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<users> users => Set<users>();
}