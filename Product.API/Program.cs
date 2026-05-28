using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using Product.Service.Abstraction;
using Product.Service.Implementation;

using Product.Store.Abstraction;
using Product.Store.Implementation;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Adds controller services
/// </summary>
builder.Services.AddControllers();

/// <summary>
/// Registers Swagger services
/// </summary>
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc
    (
        "v1",
        new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "Product API",
            Version = "v1"
        }
    );

    // XML Comments
    var xmlFile =
        $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    //c.IncludeXmlComments(xmlPath);

    // JWT Authentication setup for Swagger
    c.AddSecurityDefinition
    (
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type =
                Microsoft.OpenApi.Models.SecuritySchemeType.Http,

            Scheme = "Bearer",

            BearerFormat = "JWT",

            In =
                Microsoft.OpenApi.Models.ParameterLocation.Header,

            Description =
                "Enter JWT token like: Bearer YOUR_TOKEN"
        }
    );

    c.AddSecurityRequirement
    (
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type =
                                Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,

                            Id = "Bearer"
                        }
                },

                new string[] {}
            }
        }
    );
});


/// <summary>
/// Registers Dependency Injection services
/// </summary>
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<ICustomerStore, CustomerStore>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IAuthStore, AuthStore>();

/// <summary>
/// Configures JWT Authentication
/// </summary>
builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]
                    )
                )
        };
});

/// <summary>
/// Configures Authorization
/// </summary>
builder.Services.AddAuthorization();

var app = builder.Build();

/// <summary>
/// Configures Swagger middleware
/// </summary>
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API V1");

    c.RoutePrefix = string.Empty;
});

/// <summary>
/// Redirects HTTP requests to HTTPS
/// </summary>
app.UseHttpsRedirection();

/// <summary>
/// Enables Authentication middleware
/// </summary>
app.UseAuthentication();

/// <summary>
/// Enables Authorization middleware
/// </summary>
app.UseAuthorization();

/// <summary>
/// Maps controller endpoints
/// </summary>
app.MapControllers();

app.Run();