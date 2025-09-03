
public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseRequestTimer(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            await next();
            sw.Stop();
            Console.WriteLine($"Request took {sw.ElapsedMilliseconds}ms");
        });
    }
}
