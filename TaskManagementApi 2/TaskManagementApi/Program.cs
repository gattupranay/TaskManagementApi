using TaskManagementApi.Repositories;
using TaskManagementApi.Services;
using TaskManagementApi.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
// This is where Dependency Injection is configured

// Register our services, repositories, and validators
// Singleton means one instance is created and shared for the entire application lifetime
builder.Services.AddSingleton<ITaskRepository, TaskRepository>();
builder.Services.AddSingleton<ITaskValidator, TaskValidator>();
builder.Services.AddSingleton<ITaskService, TaskService>();

// Add controllers (API endpoints)
builder.Services.AddControllers();

// Add Swagger for API documentation (makes testing easier)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI in development mode
    // This gives you a web interface to test your API
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5000");

// This line makes the Program class accessible to test projects
// It's needed for integration testing
public partial class Program { }