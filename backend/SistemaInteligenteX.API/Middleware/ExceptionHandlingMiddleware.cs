using System.Net;
using System.Text.Json;
using FluentValidation;
using SistemaInteligenteX.Application.Exceptions;

namespace SistemaInteligenteX.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado ocorreu");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            var message = "Ocorreu um erro interno no servidor.";
            object? errors = null;

            if (exception is NotFoundException notFound)
            {
                code = HttpStatusCode.NotFound;
                message = notFound.Message;
            }
            else if (exception is ValidationException validationEx)
            {
                code = HttpStatusCode.BadRequest;
                message = "Erro de validação";
                errors = validationEx.Errors.Select(e => new
                {
                    Property = e.PropertyName,
                    Error = e.ErrorMessage
                }).ToList();
            }
            else if (exception is ArgumentException || exception is ArgumentNullException)
            {
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
            }

            object response;
            if (errors != null)
            {
                response = new { error = message, validationErrors = errors };
            }
            else
            {
                response = new { error = message };
            }

            var result = JsonSerializer.Serialize(response);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsync(result);
        }
    }
}

