using LibrarayManagementWebApi.Data;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.Repositories;
using LibrarayManagementWebApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<LiraryManagementWebApiContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Repositories
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IBorrowRecordRepository, BorrowRecordRepository>();

// Unit Of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddScoped<IAuthorService, AuthorsService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IcategoryService, CategoriesService>();
builder.Services.AddScoped<IMemberService, MembersService>();
builder.Services.AddScoped<IBorrowBookService, BorrowRecordService>();
builder.Services.AddScoped<IPublisherService, PublisherService>(); 

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
