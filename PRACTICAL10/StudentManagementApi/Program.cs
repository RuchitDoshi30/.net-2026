using StudentManagementApi.Data;
using StudentManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<StudentRepository>();

var app = builder.Build();

// Custom ASP.NET Core Middleware Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

await app.Services.GetRequiredService<StudentRepository>().InitializeAsync();

app.Run();
