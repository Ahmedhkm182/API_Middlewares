namespace Task1_API.Middlewares
{
    public class PrintMiddleware
    {
        private readonly RequestDelegate _next;

        public PrintMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine(">> PrintMiddleware: Hello from Middleware!");

            await _next(context);
        }
    }

    
    public static class SimpleMiddlewareExtensions
    {
        public static IApplicationBuilder UseSimpleMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<PrintMiddleware>();
        }
    }
}
