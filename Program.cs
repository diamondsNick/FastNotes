using FastNotes.Data;
using FastNotes.Models.DTOs;
using FastNotes.Models.Entities;
using FastNotes.Services.Implementations;
using FastNotes.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FastNotes API",
        Version = "v1",
        Description = "API for FastNotes project"
    });
});
builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApiDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

builder.Services.AddScoped<IBaseMapper<User, UserDTO>, UserMapper>();
builder.Services.AddScoped<IBaseMapper<Note, NoteDTO>, NoteMapper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
