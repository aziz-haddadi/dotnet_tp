using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;
using TP2.Services;
using TP2.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Generic Repository
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Register Specific Repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// Register services
builder.Services.AddScoped<IMovieService, MovieService>();

// Register interceptor (ONLY ONCE)
builder.Services.AddSingleton<AuditInterceptor>();

// Configure Entity Framework and SQL Server + attach interceptor
builder.Services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
{
    var interceptor = serviceProvider.GetRequiredService<AuditInterceptor>();

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(interceptor);
});

var app = builder.Build();

// ------------------ SEED DATABASE ------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate(); // Apply all pending migrations

    // 1️⃣ Genres
    if (!db.Genres.Any())
    {
        db.Genres.AddRange(
            new Genre { GenreName = "Action" },
            new Genre { GenreName = "Comedy" },
            new Genre { GenreName = "Drama" }
        );
        db.SaveChanges();
    }

    // 2️⃣ MembershipTypes
    if (!db.MembershipTypes.Any())
    {
        db.MembershipTypes.AddRange(
            new MembershipType { SignUpFee = 100, DurationInMonth = 12, DiscountRate = 40 },
            new MembershipType { SignUpFee = 50, DurationInMonth = 6, DiscountRate = 30 }
        );
        db.SaveChanges();
    }

    // 3️⃣ Movies (seed AFTER Genres exist)
    if (!db.Movies.Any())
    {
        var actionGenre = db.Genres.First(g => g.GenreName == "Action").Id;
        var comedyGenre = db.Genres.First(g => g.GenreName == "Comedy").Id;

        db.Movies.AddRange(
            new Movie { Name = "Movie A", GenreId = actionGenre, Stock = 5, DateAjoutMovie = DateTime.Now, ImageFile="action.jpg" },
            new Movie { Name = "Movie B", GenreId = comedyGenre, Stock = 10, DateAjoutMovie = DateTime.Now, ImageFile="comedy.jpg" }
        );
        db.SaveChanges();
    }

    // 4️⃣ Customers or CustomerMovie can be seeded here if needed
}
// ---------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customer}/{action=Index}/{id?}");

app.Run();
    