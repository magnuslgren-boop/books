using BookLibrary.Api;
using BookLibrary.Common;
using BookLibrary.DataAccess;
using BookLibrary.DataAccess.Middlewares;
using BookLibrary.DataAccess.Repositories;
using BookLibrary.Domain;
using Microsoft.EntityFrameworkCore;

const string frontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDatabase")));
builder.Services.AddScoped<ILibraryDbContext>(sp => sp.GetRequiredService<LibraryDbContext>());

builder.Services.AddScoped<BusinessContext>();
builder.Services.AddScoped<IBusinessContext>(sp => sp.GetRequiredService<BusinessContext>());
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<IBookCatalogService, BookCatalogService>();
builder.Services.AddScoped<ILoanService, LoanService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
    options.AddPolicy(frontendCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseCors(frontendCorsPolicy);
app.UseHttpsRedirection();

app.UseMiddleware<UserContextMiddleware>();
app.UseMiddleware<TransactionMiddleware>();

app.UseAuthorization();
app.MapControllers();

app.Run();
