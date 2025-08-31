using Api.Extensions;
using Api.Middleware;
using Application;
using Domain.Constants;
using Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

var AllowOrigins = configuration.GetSection(DefaultConstants.AllowedOrigins).Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(DefaultConstants.MyAllowSpecificOrigins, builder =>
    {
        if (AllowOrigins is string[])
        {
            builder
                .WithOrigins(AllowOrigins)
                .SetIsOriginAllowedToAllowWildcardSubdomains()
                .SetIsOriginAllowed((url) =>
                {
                    var uri = new Uri(url);
                    return AllowOrigins.Any(p => url.StartsWith(p, StringComparison.OrdinalIgnoreCase));
                })
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
                .Build();
        }
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var key = configuration.GetSection(DefaultConstants.KeysJwt).Get<string>() ?? string.Empty;
var keyByte = Encoding.ASCII.GetBytes(key);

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
            IssuerSigningKey = new SymmetricSecurityKey(keyByte),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

builder.Services.AddSwagger();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

var app = builder.Build();
app.UseCors(DefaultConstants.MyAllowSpecificOrigins);
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseRouting();
app.MapControllers();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    if (endpoints is not null)
    {
        endpoints.MapHub<SignalRHubService>("/api/ws").AllowAnonymous();
    }
});

app.Run();
