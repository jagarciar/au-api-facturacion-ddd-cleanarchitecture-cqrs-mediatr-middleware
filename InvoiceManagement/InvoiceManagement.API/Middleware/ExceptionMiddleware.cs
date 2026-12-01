using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Domain.Exceptions;

namespace InvoiceManagement.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (ExceptionDomain ex)
            {
                httpContext.Response.StatusCode = 400; // Bad Request
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (ExceptionApplication ex)
            {
                httpContext.Response.StatusCode = 400; // Bad Request
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                httpContext.Response.StatusCode = 500; // Internal Server Error
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
        }
    }
}
