using ProjectService.Data;
using ProjectService.HttpClients;
using ProjectService.Repositories;
using ProjectService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

var employeeServiceUrl = builder.Configuration["EmployeeServiceUrl"]
    ?? throw new InvalidOperationException("EmployeeServiceUrl is not configured.");

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(connectionString));

// Typed HTTP client — IHttpClientFactory manages handler pooling and DNS refresh
builder.Services.AddHttpClient<IEmployeeServiceClient, EmployeeServiceClient>(c =>
    c.BaseAddress = new Uri(employeeServiceUrl));

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectService, ProjectService.Services.ProjectService>();

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Project Service API", Version = "v1" });
});

var app = builder.Build();

// Auto-create DB schema with retry (waits for SQL Server to start)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (int attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            break;
        }
        catch (Exception ex) when (attempt < 10)
        {
            Console.WriteLine($"[ProjectService] DB not ready (attempt {attempt}): {ex.Message}");
            Thread.Sleep(3000);
        }
    }
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Service API v1");
    c.RoutePrefix = string.Empty;
});

app.MapControllers();
app.Run();
