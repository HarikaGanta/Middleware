
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("https://myspa.com").AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddResponseCompression();
builder.Services.AddOutputCache();

var app = builder.Build();


// ---------------------
// 1. Error Handling
// ---------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler(appBuilder =>
    {
        appBuilder.Run(async context =>
        {
            var exceptionHandler = context.Features.Get<IExceptionHandlerPathFeature>();
            var errorMessage = exceptionHandler?.Error.Message ?? "Unexpected error";

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\":\"{errorMessage}\"}}");
        });
    });
    app.UseHsts();
}

// ---------------------
// 2. Security & Transport
// ---------------------
app.UseHttpsRedirection();

// ---------------------
// 3. Static Files
// ---------------------
app.UseStaticFiles(); // serves wwwroot files

// ---------------------
// 4. Routing
// ---------------------
app.UseRouting();

// ---------------------
// 5. CORS
// ---------------------
app.UseCors("AllowFrontend");

// ---------------------
// 6. Performance
// ---------------------
app.UseResponseCompression();
app.UseOutputCache();

// ---------------------
// 7. Custom Middlewares
// ---------------------

// Inline middleware
app.Use(async (context, next) =>
{
    Console.WriteLine("Inline middleware before next");
    await next();
    Console.WriteLine("Inline middleware after next");
});

// Class-based middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Extension middleware
app.UseRequestTimer();

// Map branch
app.Map("/admin", adminApp =>
{
    adminApp.Run(async context =>
    {
        await context.Response.WriteAsync("Welcome to the Admin area!");
    });
});

// ---------------------
// 8. Controllers (endpoints)
// ---------------------
app.MapControllers();

// ---------------------
// 9. Terminal Middleware (Run)
// ---------------------
app.Run(async context =>
{
    await context.Response.WriteAsync("Hello from terminal Run middleware!");
});

app.Run();
