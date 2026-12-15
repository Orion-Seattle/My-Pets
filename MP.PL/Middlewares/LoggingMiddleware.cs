using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace MP.PL.Middlewares;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid().ToString("N");

        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Anonymous";

        var requestBody = await GetRequestBodyAsync(context.Request);

        var url = $"{context.Request.Path}{context.Request.QueryString}";

        _logger.LogInformation
        (
            "\n\n========================[INCOMING]========================" +
            "\nRequest [{CorrelationId}]\nUser: {UserId}\nMethod: {Method}\nURL: {Url}\nBody: {Body}\n" +
            "==========================================================\n\n",
            correlationId, userId, context.Request.Method, url, MaskSensitiveData(requestBody)
        );

        var origResponseBody = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);
        }
        finally
        {
            var responseBodyText = await GetResponseBodyAsync(context.Response);

            await responseBody.CopyToAsync(origResponseBody);

            _logger.LogInformation
            (
                "\n\n========================[OUTCOMING]========================" +
                "\nResponse [{CorrelationId}]\nUser: {UserId}\nStatus: {StatusCode}\nBody: {Body}\n" +
                "===========================================================\n\n",
                correlationId, userId, context.Response.StatusCode, MaskSensitiveData(responseBodyText)
            );
        }
    }

    private async Task<string> GetRequestBodyAsync(HttpRequest request)
    {
        request.EnableBuffering();
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();

        request.Body.Position = 0;

        return body;
    }

    private async Task<string> GetResponseBodyAsync(HttpResponse response)
    {
        response.Body.Seek(0, SeekOrigin.Begin);
        var text = await new StreamReader(response.Body).ReadToEndAsync();
        response.Body.Seek(0, SeekOrigin.Begin);

        return text;
    }

    private string MaskSensitiveData(string jsonBody)
    {
        if (string.IsNullOrWhiteSpace(jsonBody))
        {
            return jsonBody;
        }

        string pattern = @"(""(password|newPassword)""\s*:\s*"")([^""]+)("")";

        return Regex.Replace(jsonBody, pattern, "$1*********$4", RegexOptions.IgnoreCase);
    }
}
