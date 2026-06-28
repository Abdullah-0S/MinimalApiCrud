using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UserAuth.Data;
using UserAuth.Profiles;
using UserAuth.Routes;
using UserAuth.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddAutoMapper(cfg =>{cfg.AddProfile<UserMappingProfile
>();});



// builder.Services.AddSingleton<IUserService,UserService>();
// builder.Services.AddSingleton<IUserRepository,UserMemoryRepository>();// In memory List

builder.Services.AddScoped<IUserService,UserService>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); 
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IUserRepository,UserDbRepository>();// Db

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}
// Routes/Auth.cs
app.MapAuthRoutes();


app.Run();
