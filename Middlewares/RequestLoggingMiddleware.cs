
namespace Task1_API.Middlewares
{
    public class RequestLoggingMiddleware : IMiddleware
    {

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            
            var path = context.Request.Path;

           
            await next(context);

            
            var statusCode = context.Response.StatusCode;

            Console.WriteLine($"[Request Info] Path: {path}, StatusCode: {statusCode}");
        }

    }
}
