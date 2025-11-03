namespace middleware_practice_code.Middlewares
{
    public class Authentication
    {
        private readonly RequestDelegate _next;

        public Authentication(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //Request phase
            if (!IsAuthenticated(context))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return; //Stop further processing
            }

            await _next(context); //call next middleware in the pipeline
        }

        private bool IsAuthenticated(HttpContext context)
        {
            //Simple authentication check (for demonstration purposes)
            //In a real application, you would check headers, tokens, etc.
            return true;
        }
    }
}
