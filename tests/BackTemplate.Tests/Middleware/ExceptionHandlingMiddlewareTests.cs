using BackTemplate.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BackTemplate.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    private static async Task<HttpContext> RunAsync(Exception exception, CancellationToken aborted = default)
    {
        var context = new DefaultHttpContext
        {
            RequestAborted = aborted,
            RequestServices = new ServiceCollection()
                .AddSingleton<IHostEnvironment>(new HostingEnvironment { EnvironmentName = "Production" })
                .BuildServiceProvider(),
        };
        context.Response.Body = new MemoryStream();

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw exception, NullLogger<ExceptionHandlingMiddleware>.Instance);
        await middleware.InvokeAsync(context);
        return context;
    }

    [Fact]
    public async Task Unexpected_error_is_a_problem_document_without_details()
    {
        var context = await RunAsync(new InvalidOperationException("secret detail"));

        Assert.Equal(500, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        context.Response.Body.Position = 0;
        Assert.DoesNotContain("secret detail", await new StreamReader(context.Response.Body).ReadToEndAsync());
    }

    [Fact]
    public async Task Request_cancelled_by_the_client_is_not_a_server_error()
    {
        var context = await RunAsync(new OperationCanceledException(), new CancellationToken(canceled: true));

        Assert.Equal(499, context.Response.StatusCode);
    }
}
