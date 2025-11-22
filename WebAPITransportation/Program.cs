using System.Text.Json;
using Domain;
using Domain.Entities.Location;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString: builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());

using (var serviceScope = app.Services.CreateScope())
{
    var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    if (!context.Countries.Any())
    {
        using (StreamReader r = new StreamReader("./countries.json"))
        {
            string json = r.ReadToEnd();
            List<CountryEntity> items = JsonSerializer.Deserialize<List<CountryEntity>>(json);
            foreach (CountryEntity item in items)
            {
                Console.WriteLine(JsonSerializer.Serialize(item));
            }
            context.Countries.AddRange(items);
            context.SaveChanges();
        }
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();
app.Run();