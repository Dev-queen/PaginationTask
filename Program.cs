using WebApplication6.Repo;
using WebApplication6.Repo.Interfaces;
using WebApplication6.Services;
using WebApplication6.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<IProductRepo, ProductRepo>();
builder.Services.AddSingleton<IProductService, ProductService>();


builder.Services.AddSingleton<ITaskRepo, TaskRepo>();
builder.Services.AddSingleton<ITaskService, TaskService>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
