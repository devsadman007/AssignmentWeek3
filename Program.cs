using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// STEP 1: Add Rate Limiting (Beginner Friendly)
// Allow 3 requests every 10 seconds PER CLIENT IP
// ---------------------------------------------------------
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429; // Ensure proper status

    options.AddFixedWindowLimiter("SimplePolicy", config =>
    {
        config.PermitLimit = 3;            // Allow 3 requests
        config.Window = TimeSpan.FromSeconds(10); // Per 10 seconds
        config.QueueLimit = 0;             // Do NOT queue requests
        config.AutoReplenishment = true;
    });
});

var app = builder.Build();

// ---------------------------------------------------------
// STEP 2: Handle 429 Errors (MUST BE BEFORE UseRateLimiter)
// ---------------------------------------------------------
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == 429)
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("""
        { "error": "You are sending too many requests. Wait a few seconds." }
        """);
    }
});

// ---------------------------------------------------------
// STEP 3: Enable Rate Limiter
// ---------------------------------------------------------
app.UseRateLimiter();

// ---------------------------------------------------------
// STEP 4: Test Endpoint
// ---------------------------------------------------------
app.MapGet("/hello", () =>
{
    return new { message = "Hello World!" };
})
.RequireRateLimiting("SimplePolicy");

app.Run();
