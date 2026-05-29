using Microsoft.EntityFrameworkCore;
using RPGame.Data;
using RPGame.Repositories;
using RPGame.Services;     

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<ClasseRepository>();
builder.Services.AddScoped<ItemRepository>();
builder.Services.AddScoped<PersonagemRepository>();


builder.Services.AddScoped<ClasseService>();
builder.Services.AddScoped<ItemService>();
builder.Services.AddScoped<PersonagemService>();



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();