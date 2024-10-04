using Logic_Layer_Service;
using Data_Access_Layer;
using Logic_Layer;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Register repositories
builder.Services.AddScoped<AnimeRepository>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new AnimeRepository(connectionString);
});

builder.Services.AddScoped<UserRepository>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new UserRepository(connectionString);
});

builder.Services.AddScoped<CommentRepository>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    var animeRepository = provider.GetRequiredService<AnimeRepository>();
    var userRepository = provider.GetRequiredService<UserRepository>();

    return new CommentRepository(connectionString, animeRepository, userRepository);
});

// Register services
builder.Services.AddScoped<AnimeService>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new AnimeService(connectionString);
});

builder.Services.AddScoped<CommentService>(provider =>
{
    var commentRepository = provider.GetRequiredService<CommentRepository>();
    return new CommentService(commentRepository);
});

// Register UserService
builder.Services.AddScoped<UserService>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new UserService(connectionString);
});

builder.Services.AddScoped<RatingService>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new RatingService(connectionString);
});

// Configure authentication and authorization
builder.Services.AddAuthentication("Cookies")
       .AddCookie("Cookies", options =>
       {
           options.LoginPath = "/Login";
           options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
       });

builder.Services.AddAuthorization();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
