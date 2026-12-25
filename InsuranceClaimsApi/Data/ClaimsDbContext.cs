


using Microsoft.EntityFrameworkCore;

public class CliamsDbContext : DbContext
{
    public CliamsDbContext(DbContextOptions<CliamsDbContext> options)
    : base(options) { }
}