using API.ExceptionsHandler;
using API.Middleware;
using BAL.IServices;
using BAL.Mappings;
using DAL.Data;
using DAL.Interfaces;
using DAL.Interfaces.Generaic; 
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);



builder.Host.UseSerilog((context, services, logger) =>
{
    logger
        .MinimumLevel.Information()
        .Enrich.FromLogContext()

      
        .WriteTo.Logger(l => l
            .Filter.ByExcluding("LogType = 'Error'")
            .WriteTo.File(
                "Logs/Information/information-.txt",
                rollingInterval: RollingInterval.Day))

      
        .WriteTo.Logger(l => l
            .Filter.ByIncludingOnly("LogType = 'Error'")
            .WriteTo.File(
                "Logs/Errors/error-.txt",
                rollingInterval: RollingInterval.Day))

        .WriteTo.Console();
});

builder.Services.AddDbContext<APPDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IAppDbContext>(provider =>
    provider.GetRequiredService<APPDbContext>());

builder.Services.AddScoped(
    typeof(IGeneraicWriteRepository<>), typeof(GeneraicRepository<>));


builder.Services.Scan(scan => scan
    
    .FromAssemblies(typeof(IAuthorRepository).Assembly)
    .AddClasses(c => c.Where(t => t.Name.EndsWith("Repository")))
    .AsImplementedInterfaces()
    .WithScopedLifetime()


    .FromAssemblies(typeof(IAuthorService).Assembly)
    .AddClasses(c => c.Where(t => t.Name.EndsWith("Service")))
    .AsImplementedInterfaces()
    .WithScopedLifetime()
);

builder.Services.AddAutoMapper(typeof(AuthorProfile));

// Register your structural Patterns
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddExceptionHandler<GlobalExceptionsHandler>();
//builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseExceptionHandler();
app.UseMiddleware<ExceptionMiddleware>();

app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.Run();
