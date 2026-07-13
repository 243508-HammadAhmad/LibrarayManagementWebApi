using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.Generaic;
using LibrarayManagementWebApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<LiraryManagementWebApiContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddScoped(
    typeof(IGeneraicWriteRepository<>),typeof(GeneraicRepository<>));

//Scrutor

builder.Services.Scan(scan => scan
    .FromAssemblyOf<Program>()

    .AddClasses(c => c.Where(t => t.Name.EndsWith("Repository")))
    .AsImplementedInterfaces()
    .WithScopedLifetime()

    .AddClasses(c => c.Where(t => t.Name.EndsWith("Service")))
       .AsImplementedInterfaces()
    .WithScopedLifetime()
);
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
// Unit Of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();