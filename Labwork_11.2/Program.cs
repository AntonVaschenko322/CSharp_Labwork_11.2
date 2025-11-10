using Labwork_11._2.Data;
using Labwork_11._2.Models;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddDbContext<APIContext>
//    (u => u.UseInMemoryDatabase("Nord"));

builder.Services.AddDbContext<APIContext>(options =>
    options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=master;Trusted_Connection=true;"));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<APIContext>();

//    // Добавляем регионы, если их нет
//    if (!context.Regions.Any())
//    {
//        context.Regions.AddRange(
//            new Region { RegionId = 1, RegionDescription = "Eastern" },
//            new Region { RegionId = 2, RegionDescription = "Western" },
//            new Region { RegionId = 3, RegionDescription = "Northern" },
//            new Region { RegionId = 4, RegionDescription = "Southern" }
//        );
//        await context.SaveChangesAsync();
//        Console.WriteLine("✅ Test data added to InMemory database");
//    }
//}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

