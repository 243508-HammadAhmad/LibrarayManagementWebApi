using BAL.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Shared.Responses;

namespace API.ExceptionsHandler
{
    public class GlobalExceptionsHandler : IExceptionHandler
    {

        private readonly ILogger _logger;
        public GlobalExceptionsHandler(ILogger<GlobalExceptionsHandler> logger)
        { _logger = logger; }



        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,Exception exception,CancellationToken cancellationToken)
        {
         
            _logger.LogError(exception, exception.Message);

            
            int statusCode = exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,

                BadRequestException => StatusCodes.Status400BadRequest,

                        ConflictException => StatusCodes.Status409Conflict,
                            _ => StatusCodes.Status500InternalServerError
            };

           
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            // Create Response Object
            var response = new ApiResponse
            {
                Success = false,
                StatusCode = statusCode,
               Message = exception is NotFoundException
                    || exception is BadRequestException
           || exception is ConflictException
        ? exception.Message
        : "An unexpected error occurred."
            };

            // Return JSON
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
