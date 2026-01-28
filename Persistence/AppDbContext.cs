using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class AppDbContext(DbContextOptions options):DbContext(options)
{
    public required DbSet<User> Users { get; set; }
    public required DbSet<Book> Books { get; set; }
}