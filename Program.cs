using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

var app = builder.Build();

// Development exception page
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// 1. Error-handling middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unhandled Exception: {ex.Message}");

        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var errorResponse = new
        {
            error = "Internal server error."
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse);

        await context.Response.WriteAsync(jsonResponse);
    }
});

// 2. Authentication middleware
app.Use(async (context, next) =>
{
    string validToken = "my-secret-token";

    string? token = context.Request.Headers["Authorization"];

    if (string.IsNullOrEmpty(token))
    {
        context.Response.StatusCode = 401;

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Unauthorized. Token is missing."
        });

        return;
    }

    if (token != validToken)
    {
        context.Response.StatusCode = 401;

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Unauthorized. Invalid token."
        });

        return;
    }

    await next();
});

// 3. Logging middleware
app.Use(async (context, next) =>
{
    string method = context.Request.Method;
    string path = context.Request.Path;

    Console.WriteLine($"Incoming Request: {method} {path}");

    await next();

    int statusCode = context.Response.StatusCode;

    Console.WriteLine($"Response Status Code: {statusCode}");
});

app.UseAuthorization();

app.MapControllers();

app.Run();