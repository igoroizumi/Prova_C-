using Microsoft.EntityFrameworkCore;
using Rafael.Models;

namespace Rafael.Data;

public class Igor_Rafael : DbContext
{
    public Igor_Rafael(DbContextOptions<Igor_Rafael> options)
        : base(options) { }
    public DbSet<Livro> Livros { get; set; }
}
