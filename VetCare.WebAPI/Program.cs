
using Microsoft.EntityFrameworkCore;
using VetCare.DataAccess.Abstract;
using VetCare.DataAccess.Concrete;
using VetCare.DataAccess.Context;
using VetCare.Business.Abstract;
using VetCare.Business.Concrete;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DefaultConnection bağlantı bilgisi bulunamadı.");
}

builder.Services.AddDbContext<VetCareDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));


builder.Services.AddScoped(
    typeof(IGenericService<>),
    typeof(GenericService<>));

builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapControllers();
}

app.Run();
