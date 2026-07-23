using BAL.Exceptions;
using Serilog;
using Shared.Responses;
using System.Net;
using System.Text.Json;

namespace API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            { await _next(context);
            }
            catch (Exception ex)
            {
                Log.ForContext("LogType", "Error")
    .Error(ex, "An unhandled exception occurred.");

                HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

                switch (ex)
                {
                    case BadRequestException:
                        statusCode = HttpStatusCode.BadRequest;
                        break;

                    case NotFoundException:
                        statusCode = HttpStatusCode.NotFound;
                        break;

                    case ConflictException:
                        statusCode = HttpStatusCode.Conflict;
                        break;

                    default:
                        statusCode = HttpStatusCode.InternalServerError;
                        break;
                }

                context.Response.StatusCode = (int)statusCode;
                context.Response.ContentType = "application/json";

                var response = new ApiResponse
                {
                    Success = false,
                    StatusCode = (int)statusCode,
                    Message = ex.Message
                };

                var json = JsonSerializer.Serialize(response);//converting our response obj to json okokkkkk

                await context.Response.WriteAsync(json);
            }
        }
    }
}