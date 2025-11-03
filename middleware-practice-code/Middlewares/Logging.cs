namespace middleware_practice_code.Middlewares
{
    public class Logging
    {
        private readonly RequestDelegate _next;

        public Logging(RequestDelegate next)
        {
            _next= next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 👉 Request phase
            loggingWhileRequest(context);

            await _next(context); // call next middleware in the pipeline

            // 👉 Response phase
            loggingWhileResponse(context);

        }

        private void loggingWhileRequest(HttpContext context)
        {
            Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
        }

        private void loggingWhileResponse(HttpContext context)
        {
            Console.WriteLine($"Response: {context.Response.StatusCode}");
        }
    }
}
