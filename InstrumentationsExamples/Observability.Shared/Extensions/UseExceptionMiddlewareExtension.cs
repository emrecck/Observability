using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Observability.Shared.DTOs;

namespace Observability.Shared.Extensions;

public static class UseExceptionMiddlewareExtension
{
    public static void UseExceptionMiddleware(this WebApplication app)
    {
        app.UseExceptionHandler(configure =>
        {
            configure.Run(async context =>
            {
                var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();

                context.Response.StatusCode = 500;

                var response = ResponseDto<string>.Fail(exceptionFeature!.Error.Message);

                await context.Response.WriteAsJsonAsync(response);
            });

        });
    }
}
