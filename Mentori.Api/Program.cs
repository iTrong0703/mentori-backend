using Mentori.Infrastructure.DependencyInjection;
using Mentori.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Mentori API",
        Version = "v1"
    });
});


// DI wiring
builder.Services.AddInfrastructure(builder.Configuration)
                .AddMentorRepositoriesAndServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    await app.MigrateAndSeedDevAsync();
}

app.MapControllers();

app.Run();
