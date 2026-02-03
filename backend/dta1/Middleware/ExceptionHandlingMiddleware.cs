using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using dta1.Contracts;

namespace dta1.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await WriteErrorAsync(context, ex);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
            throw ex;

        var error = MapError(ex);

        context.Response.Clear();
        context.Response.StatusCode = error.Status;
        context.Response.ContentType = "application/json; charset=utf-8";

        await context.Response.WriteAsync(JsonSerializer.Serialize(error, JsonOptions));
    }

    private static ApiErrorResponse MapError(Exception ex)
    {
        var status = StatusCodes.Status500InternalServerError;
        var title = "Internal Server Error";
        var details = "An unexpected error occurred.";

        switch (ex)
        {
            case DbUpdateException dbUpdateEx:
                status = StatusCodes.Status400BadRequest;
                title = "Database update error";
                details = dbUpdateEx.InnerException?.Message ?? "Failed to save changes to the database.";
                break;

            case InvalidOperationException invalidOp:
                status = StatusCodes.Status400BadRequest;
                title = "Invalid operation";
                details = invalidOp.Message;
                break;

            case ArgumentException arg:
                status = StatusCodes.Status400BadRequest;
                title = "Invalid argument";
                details = arg.Message;
                break;
        }

        return new ApiErrorResponse
        {
            Status = status,
            Title = title,
            Details = details
        };
    }
}

