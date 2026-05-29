using DL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var MyAngularCors = "_myAngularCors";

var builder = WebApplication.CreateBuilder(args);

// 🔥 Obtener la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("JGuevaraNCapas");

// 🔥 Registrar DbContext
builder.Services.AddDbContext<DsanchezProgramacionNcapasContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<BL.Usuario>();
builder.Services.AddScoped<BL.Rol>();


builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAngularCors,
                      policy =>
                      {
                          policy.WithOrigins("https://localhost:55994")
                          .AllowAnyHeader()
                          //.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowCredentials();
                      });
});



// Después de builder.Services.AddScoped<BL.Rol>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["jwtToken"];

                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyAngularCors);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
