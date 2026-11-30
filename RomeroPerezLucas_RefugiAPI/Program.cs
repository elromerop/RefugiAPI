using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.EntityFrameworkCore;
using RomeroPerezLucas_RefugiAPI.Data;
using RomeroPerezLucas_RefugiAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RefugiContext>(o =>
    o.UseSqlite(builder.Configuration
            .GetConnectionString("Refugi"))
        .UseLazyLoadingProxies());

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles;  // sense bucles
    j.Converters.Add(new JsonStringEnumConverter());     // "GOS", no 0
    j.PropertyNamingPolicy = null;                       // "Nom", com al model
    // [JsonIgnore] també amb lazy loading: es copia tal qual
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers = { t =>
        {
            foreach (var p in t.Properties.ToList())
                if (p.AttributeProvider is MemberInfo m
                    && Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                    t.Properties.Remove(p);
        } }
    };
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<AnimalController>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RefugiContext>();
    context.Database.EnsureCreated();
}
app.Run();