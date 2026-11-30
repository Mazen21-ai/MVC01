using System.Diagnostics;

namespace WebApplication1.CustomMiddlewares
{
    public class RequestTimeMiddleware
    {

        public readonly RequestDelegate _next;
        public RequestTimeMiddleware(RequestDelegate next)
        {
            this._next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            await _next(context);
            stopwatch.Stop();   
            Console.WriteLine($"{context.Request.Path}--{stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
