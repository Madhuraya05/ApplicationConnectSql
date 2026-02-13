using ApplicationConnectSql.Configurations;
using ApplicationConnectSql.Middlewares;
using ApplicationConnectSql.Models;
using ApplicationConnectSql.Validation;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

#region Serilog
builder.Configuration.AddJsonFile("serilogsettings.json");

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();
#endregion

#region Controllers + Validation
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value!.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return new BadRequestObjectResult(new
            {
                message = "Validation failed",
                errors
            });
        };
    });

builder.Services.AddValidatorsFromAssemblyContaining<StudentQueryDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();
#endregion

#region Database
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("MySqlConnection")!
    ));
#endregion

#region API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
});

builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
#endregion

#region Authentication (JWT)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                Log.Information("JWT: OnMessageReceived");
                Log.Information("Authorization Header: " +
                    context.Request.Headers["Authorization"].ToString());

                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                Log.Information("JWT: Token validated successfully");
                Log.Information("User: " + context.Principal?.Identity?.Name);
                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Log.Error("JWT: Authentication failed");
                Log.Error(context.Exception, context.Exception.Message);
                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                Log.Warning("JWT: OnChallenge triggered (401)");
                Log.Warning("Error: " + context.Error);
                Log.Warning("Error Description: " + context.ErrorDescription);
                return Task.CompletedTask;
            }
        };


        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };
    })
    .AddCookie("Cookies")
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
        options.SignInScheme = "Cookies";
    });
#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
        .WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

#region Swagger
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });

    // Update the Requirement part
//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//{
//    {
//        new OpenApiSecurityScheme
//        {
//            Reference = new BaseOpenApiReference
//            {
//                Type = ReferenceType.SecurityScheme,
//                Id = "Bearer" // This must match the definition name above
//            }
//        },
//        new string[] { }
//    }
//});
});
#endregion

#region Custom Services
builder.Services.AddApplicationServices();
builder.Services.AddMappingServices();
#endregion

Log.Information("Application starting up");

var app = builder.Build();

Log.Information("Application built successfully");
app.UseMiddleware<GlobalExceptionMiddleware>();
#region Middleware
if (app.Environment.IsDevelopment())
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        foreach (var desc in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{desc.GroupName}/swagger.json",
                $"Students API {desc.GroupName.ToUpperInvariant()}"
            );
        }
    });
}

app.Map("/m1", appMap =>
{
    //These extensions are used as a convention for branching the pipeline. The map branches the request pipeline based on matches of the given request path. If the request path starts with the given path, the branch is executed
    appMap.Run(async context =>
    {
        await context.Response.WriteAsync("Hello from app.MAP");
    });
});
//This middleware component may expose Run[Middleware] methods that are executed at the end of the pipeline. Generally, this acts as a terminal middleware and is added at the end of the request pipeline, as it cannot call the next middleware
app.UseStaticFiles();
app.UseCors("FrontendPolicy");
app.UseHttpsRedirection();
//app.Use(async (context, next) =>
//{
//    Log.Information("Incoming Request: {Method} {Path}",
//        context.Request.Method,
//        context.Request.Path);

//    await next();

//    Log.Information("Outgoing Response: {StatusCode}",
//        context.Response.StatusCode);
//});
app.UseAuthentication();
app.UseAuthorization();
app.UseLogReq(); //This is used to configure multiple middleware, unlike app.Run(), We can include the next parameter into it, which calls the next request delegate in the pipeline. We can also short-circuit (terminate) the pipeline by not calling the next parameter. 
app.MapControllers();
#endregion

app.Run();
