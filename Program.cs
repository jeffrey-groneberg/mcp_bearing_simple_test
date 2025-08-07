using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Math Operations API", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Math Operations API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
    });
}

// Math operations endpoints
app.MapPost(
        "/math/add",
        (MathRequest request) =>
        {
            var result = request.A + request.B;
            return Results.Ok(new MathResponse(result));
        }
    )
    .WithName("Add")
    .WithSummary("Add two numbers")
    .WithDescription("Performs addition of two numbers");

app.MapPost(
        "/math/subtract",
        (MathRequest request) =>
        {
            var result = request.A - request.B;
            return Results.Ok(new MathResponse(result));
        }
    )
    .WithName("Subtract")
    .WithSummary("Subtract two numbers")
    .WithDescription("Performs subtraction of two numbers (A - B)");

app.MapPost(
        "/math/multiply",
        (MathRequest request) =>
        {
            var result = request.A * request.B;
            return Results.Ok(new MathResponse(result));
        }
    )
    .WithName("Multiply")
    .WithSummary("Multiply two numbers")
    .WithDescription("Performs multiplication of two numbers");

app.MapPost(
        "/math/divide",
        (MathRequest request) =>
        {
            if (request.B == 0)
            {
                return Results.BadRequest(new ErrorResponse("Division by zero is not allowed"));
            }

            var result = request.A / request.B;
            return Results.Ok(new MathResponse(result));
        }
    )
    .WithName("Divide")
    .WithSummary("Divide two numbers")
    .WithDescription("Performs division of two numbers (A / B)");

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck")
    .WithSummary("Health check endpoint");

app.Run();

// Models
public record MathRequest(double A, double B);

public record MathResponse(double Result);

public record ErrorResponse(string Message);
