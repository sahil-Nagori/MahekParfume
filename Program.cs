using MahekParfumeAPI;
using MahekParfumeAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MahekParfumeAPI",
        Version = "v1",
        Description = "API for managing perfume shop data"
    });
});

// Register DbContext
builder.Services.AddDbContext<MahekParfumeDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Services
builder.Services.AddScoped<ICustomerAddressServices, CustomerAddressServices>();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MahekParfumeAPI v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Root endpoint
app.MapGet("/", () => "Welcome to MahekParfumeAPI! 🚀 Use /swagger to explore the API.");

app.Run();
