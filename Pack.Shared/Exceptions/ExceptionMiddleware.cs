using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Shared.Exceptions;

internal sealed class ExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);

        }
        catch (PackException e)
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var errorCode = "Error message";
            var json = JsonSerializer.Serialize(new
            {
                error = e.Message,
                code = errorCode
            });
            await context.Response.WriteAsync(json);

        }
    }
}