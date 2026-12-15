using FreelancePlatform.Application.Common.Respose;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FreelancePlatform.Api.Extensions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (code, message) = exception switch
        {
            UnauthorizedAccessException => (401, "Unauthorized"),

            BadHttpRequestException bad => (bad.StatusCode, "Некорректный запрос"),
            OverflowException oe when oe.StackTrace?.Contains("Newtonsoft.Json") == true
                => (400, "Числовое значение вне допустимого диапазона"),
            Newtonsoft.Json.JsonException => (400, "Некорректный формат тела запроса"),
            System.Text.Json.JsonException => (400, "Некорректный формат тела запроса"),
            InvalidOperationException ioe when ioe.Message.Contains("null model", StringComparison.OrdinalIgnoreCase)
                => (400, "Тело запроса обязательно"),

            PostgresException { SqlState: "22021" or "22P05" or "22003" }
                => (400, "Недопустимые данные в запросе"),
            DbUpdateException { InnerException: PostgresException { SqlState: "22021" or "22P05" or "22003" } }
                => (400, "Недопустимые данные в запросе"),

            DbUpdateConcurrencyException => (409, "Данные изменены другим запросом, повторите"),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (409, "Конфликтующие данные"),
            _ => (500, "An unexpected error occurred")
        };

        if (code >= 500)
            logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        else
            logger.LogWarning("Request rejected with {Code}: {Message}", code, exception.Message);

        var errors = environment.IsDevelopment()
            ? new List<string> { exception.ToString() }
            : null;

        var result = new Result<object>
        {
            Code = code,
            Message = message,
            Errors = errors
        };

        httpContext.Response.StatusCode = code;
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsync(
            Newtonsoft.Json.JsonConvert.SerializeObject(result),
            cancellationToken);

        return true;
    }
}
