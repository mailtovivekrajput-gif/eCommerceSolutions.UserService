using eCommerce.App.Api.Middlewares;
using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// services
builder.Services.AddInfraStructure();
builder.Services.AddCore();
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.
    Add(new JsonStringEnumConverter()));
// for adding automapper to the project, we need to add the following line in the Program.cs file
builder.Services.AddAutoMapper(cfg => { }, typeof(ApplicationUsersMappingProfile).Assembly);
// for adding fluent validation to the project, we need to add the following line in the Program.cs file
builder.Services.AddFluentValidationAutoValidation();

// add swagger services to the project, we need to add the following lines in the Program.cs file
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "eCommerce API", Version = "v1" });
    c.EnableAnnotations();
    var xmlPath = Path.Combine(AppContext.BaseDirectory, "eCommerce.App.Api.xml");
    c.IncludeXmlComments(xmlPath);
});
// for adding CORS to the project, we need to add the following lines in the Program.cs file
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:4200")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// middlewares
/*
   custom middlewares should be added before the built in middlewares like routing, authentication and authorization
 */
app.UseExceptionHandleingMiddleware();

app.UseRouting();

// Swagger middleware (UI + JSON)
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
