using System.Text.Json.Serialization;
using FinalProject_WebAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<FinalProjectContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("FinalProjectContext")));


builder.Services.AddControllers()
    .AddJsonOptions(j => {
        j.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
    });

// Add CORS policy
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy
//            .AllowAnyOrigin()    // Consider restricting to your frontend domain later
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

//builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS
//app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    FinalProjectInitializer.Initializer(serviceProvider: services, DeleteDatabase: false,
        UseMigrations: true, SeedSampleData: true);
}

app.Run();
