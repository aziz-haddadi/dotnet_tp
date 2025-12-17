using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TP2.Models;

namespace TP2.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----------partie json------------
        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Movies.json");
        string movieJson = System.IO.File.ReadAllText(jsonPath);
        List<Movie> movies = JsonSerializer.Deserialize<List<Movie>>(movieJson);
        foreach (var m in movies)
        {
            modelBuilder.Entity<Movie>().HasData(m);
        }
        //----------fin partie json----------

        // --- Genre (1) ↔ (*) Movies ---
        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // --- MembershipType (1) ↔ (*) Customers ---
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.MembershipType)
            .WithMany(m => m.Customers)
            .HasForeignKey(c => c.MembershipTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        // --- Customers (*) ↔ (*) Movies (many-to-many) ---
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Movies)
            .WithMany(m => m.Customers)
            .UsingEntity<Dictionary<string, object>>(
                "CustomerMovie",
                j => j.HasOne<Movie>().WithMany().HasForeignKey("MovieId"),
                j => j.HasOne<Customer>().WithMany().HasForeignKey("CustomerId"),
                j =>
                {
                    j.HasKey("CustomerId", "MovieId");
                });

        // --- Property constraints ---
        modelBuilder.Entity<Movie>()
            .Property(m => m.Name)
            .HasMaxLength(200)
            .IsRequired();

        modelBuilder.Entity<Genre>()
            .Property(g => g.GenreName)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Customer>()
            .Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();
    }
}
