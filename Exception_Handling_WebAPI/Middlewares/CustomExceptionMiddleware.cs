using System.Net;
using System.Text.Json;

namespace Exception_Handling_WebAPI.Middlewares
{
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;

        public CustomExceptionMiddleware(RequestDelegate next, ILogger<CustomExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Continue processing
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            //    context.Response.ContentType = "application/json";
            //    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            HttpStatusCode statusCode;
            string message;

            switch (exception)
            {
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = exception.Message;
                    break;
                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = exception.Message;   
                    break;

                default:
                    statusCode = HttpStatusCode.BadRequest;
                    message = "An unexpected error occured";
                    break;
            }



            var response = new
            {
                StatusCode = (int)statusCode,
                Message = message,
                ErroType = exception.GetType().Name,
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
