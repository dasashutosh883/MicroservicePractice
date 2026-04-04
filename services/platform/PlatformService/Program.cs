using Microsoft.EntityFrameworkCore;
using platformservice.Data;
using platformservice.Repository.Interface;
using platformservice.Repository.Repositories;
using platformservice.Profiles;
using platformservice.SyncDataService.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Register AutoMapper and scan for profiles
builder.Services.AddAutoMapper(typeof(PlatformProfile));
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseInMemoryDatabase("InMem"));//for in memmory database

// builder.Services.AddDbContext<AppDbContext>(
//     options => options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnString"))); //for sql server database

builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();
builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    }

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
PrepDb.PrepPopulation(app);

await app.RunAsync();
