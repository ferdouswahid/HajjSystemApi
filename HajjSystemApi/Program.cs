using HajjSystemApi.Data;
using HajjSystemApi.Repositories;
using HajjSystemApi.Services;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register HajjSyestemDbContext for UserRegistration
builder.Services.AddDbContext<HajjSyestemDbContext>(option =>
option.UseNpgsql(builder.Configuration.GetConnectionString("HajjSystemConnectionString")));

/*
var key = Encoding.ASCII.GetBytes("aB3#xZ!9lP4$kR2qW8%gT7nD@1mF^5&V6*YhJedssHxddKLIEx@#D"); 

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false; 
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
*/


// Register repositories
builder.Services.AddScoped<IUserRegistrationRepository, UserRegistrationRepository>();

// Register application services
builder.Services.AddScoped<UserRegistrationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

