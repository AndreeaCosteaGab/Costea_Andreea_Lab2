using Microsoft.EntityFrameworkCore;

public class Costea_Andreea_Lab2Context(DbContextOptions<Costea_Andreea_Lab2Context> options) : DbContext(options)
{
    public DbSet<Costea_Andreea_Lab2.Models.Book> Book { get; set; } = default!;

    public DbSet<Costea_Andreea_Lab2.Models.Publisher> Publisher { get; set; } = default!;

    public DbSet<Costea_Andreea_Lab2.Models.Authors> Authors { get; set; } = default!;

    public DbSet<Costea_Andreea_Lab2.Models.Category> Category { get; set; } = default!;


}
