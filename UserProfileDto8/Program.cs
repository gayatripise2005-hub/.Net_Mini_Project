using Microsoft.EntityFrameworkCore;
using UserProfileDto8.Data;
using UserProfileDto8.Repository.Definition;
using UserProfileDto8.Repository.Implementation;
using UserProfileDto8.Service.Definition;
using UserProfileDto8.Service.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//Register db context
builder.Services.AddDbContext<ApplictionDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("myconn")));


//genric repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


builder.Services.AddScoped<IUserService, UserService>();


var app = builder.Build();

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
