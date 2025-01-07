using Logic_Layer_Service;
using Data_Access_Layer;
using Logic_Layer;
using Microsoft.Extensions.DependencyInjection;
using Logic_Layer.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Get connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register repository interfaces and implementations
builder.Services.AddScoped<IAnimeRepository>(provider => new AnimeRepository(connectionString));
builder.Services.AddScoped<IUserRepository>(provider => new UserRepository(connectionString));
builder.Services.AddScoped<ICommentRepository>(provider =>
{
    var userRepository = provider.GetRequiredService<IUserRepository>();
    var animeRepository = provider.GetRequiredService<IAnimeRepository>();
    return new CommentRepository(connectionString, userRepository, animeRepository);
});
builder.Services.AddScoped<IRatingRepository>(provider => new RatingRepository(connectionString));

builder.Services.AddScoped<AnimeService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<RatingService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RecommendationPersonalized>();
builder.Services.AddScoped<RecommendationStrategyFactory>();
builder.Services.AddScoped<RecommendationService>();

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
app.UseAuthentication(); // Add authentication middleware
app.UseAuthorization();

app.MapRazorPages();
app.Run();
