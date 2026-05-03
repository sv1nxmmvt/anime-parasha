using AnimeService.Infrastructure.Data;
using AnimeService.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AnimeService.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<AnimeDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<AnimeDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

// Application services
builder.Services.AddScoped<AnimeService.Core.Interfaces.IGenreService, AnimeService.Infrastructure.Services.GenreService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.IAnimeTitleService, AnimeService.Infrastructure.Services.AnimeTitleService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.ISeasonService, AnimeService.Infrastructure.Services.SeasonService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.IEpisodeService, AnimeService.Infrastructure.Services.EpisodeService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.ICommentService, AnimeService.Infrastructure.Services.CommentService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.ILikeService, AnimeService.Infrastructure.Services.LikeService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.IWatchHistoryService, AnimeService.Infrastructure.Services.WatchHistoryService>();
builder.Services.AddScoped<AnimeService.Core.Interfaces.IAdminService, AnimeService.Infrastructure.Services.AdminService>();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.InitializeAsync(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapControllers();

app.Run();

