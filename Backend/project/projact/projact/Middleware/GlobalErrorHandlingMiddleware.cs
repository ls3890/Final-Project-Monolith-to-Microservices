using System.Net;
using System.Text.Json;

namespace projact.Middleware
{
    /// Middleware לטיפול גלובלי בשגיאות לא מטופלות
    public class GlobalErrorHandlingMiddleware
    {
        // הזרקת RequestDelegate לטיפול בבקשות הבאות ו-ILogger לרישום שגיאות
        private readonly RequestDelegate _next;
        // ה-ILogger מאפשר לנו לרשום את השגיאות עם פרטים חשובים כמו הנתיב, שיטת הבקשה ו-TraceId
        private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;
        
        public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        //
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred. Path: {Path}, Method: {Method}, TraceId: {TraceId}",
                    context.Request.Path,
                    context.Request.Method,
                    context.TraceIdentifier);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "An internal server error occurred. Please contact support if the problem persists.",
                TraceId = context.TraceIdentifier
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }
}
