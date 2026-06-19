using Microsoft.EntityFrameworkCore;
using DocShare.Api.Models;

namespace DocShare.Api.Data{

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Document> Documents { get; set; }
}
}