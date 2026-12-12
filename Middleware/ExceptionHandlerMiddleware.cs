using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TaskManagerAPI.Exceptions;

namespace TaskManagerAPI.MiddleWare;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _log;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> log)
    {
        _next = next;
        _log = log;
    }
 
public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _log.LogError(ex,"Ada exception tidak tertangani.");
            await HandleExceptionAsync(context, ex);
        }
    }


private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType ="application/json";
        var code = HttpStatusCode.InternalServerError;
        var message = "Terjadi Kesalahan internal server";
        
        if( ex is NotFoundException)
        {
            code = HttpStatusCode.NotFound;
            message = ex.Message;
        }
        else if ( ex is ForbiddenException)
        {
            code = HttpStatusCode.Forbidden;
            message = ex.Message;
        }

        context.Response.StatusCode = (int) code;
        var result = JsonSerializer.Serialize(new{success = false, message});
        return context.Response.WriteAsync(result);
    }
}

