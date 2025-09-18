using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using TaskBoardManagement.Data;
using TaskBoardManagement.Middleware;
using TaskBoardManagement.Models;
using TaskBoardManagement.PolicyAuthorization;
using TaskBoardManagement.Repositories;

var builder = WebApplication.CreateBuilder(args);


// 1️⃣ Configure Serilog before building the host
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()  // includes context info like HTTP request properties
    .WriteTo.Console()
    .WriteTo.File("Logs/TaskBoard_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

// 2️⃣ Replace default logging with Serilog
builder.Host.UseSerilog();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TaskBoard API",
        Version = "v1"
    });

    // ✅ Add JWT Auth to Swagger
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Register custom authorization handler correctly
builder.Services.AddScoped<IAuthorizationHandler, ProjectOwnerOrManagerHandler>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ProjectOwnerOrManager", policy =>
        policy.Requirements.Add(new ProjectOwnerOrManagerRequirement()));
});




//Dependency Injection for DbContext    
builder.Services.AddDbContext<AppDbContext>(options=>
options.UseSqlServer(builder.Configuration.GetConnectionString("TaskBoardConnectionString")));


builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectMemberRepository, ProjectMemberRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
builder.Services.AddScoped<ITaskAssignmentRepository, TaskAssignmentRepository>();
builder.Services.AddScoped<ITaskTagRepository, TaskTagRepository>();



builder.Services.AddAutoMapper(typeof(Program).Assembly);



// ✅ Add JWT Auth
// ✅ Add JWT Auth with custom error responses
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
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        // ✅ Add custom 401/403 handlers here
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse(); // prevent default 401 HTML

                var correlationId = context.HttpContext.Items["CorrelationId"]?.ToString();

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var result = new
                {
                    error = "Not authenticated",
                    correlationId
                };

                return context.Response.WriteAsJsonAsync(result);
            },
            OnForbidden = context =>
            {
                var correlationId = context.HttpContext.Items["CorrelationId"]?.ToString();

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                var result = new
                {
                    error = "Forbidden - you don’t have permission",
                    correlationId
                };

                return context.Response.WriteAsJsonAsync(result);
            }
        };
    });
// ✅ Authorization policies (only once, before Build)
builder.Services.AddAuthorization();



//builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();

var app = builder.Build();
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    DbInitializer.Seed(db);
//}

// Configure the HTTP request pipeline.


app.UseMiddleware<CorrelationIdMiddleware>();

app.UseGlobalExceptionHandling();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();




app.MapControllers();

app.Run();
