using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;
using YouforceTalent.API.Utils;

namespace YouforceTalent.API.Middlewares;

public static class UseCustomExceptionHandler
{
    public static void UseCustomException(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(e =>
        {
            e.Run(async context =>
            {
                context.Response.ContentType = "application/json";

                var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();

                var statusCode = exceptionFeature.Error switch
                {
                    _ => 500
                };

                context.Response.StatusCode = statusCode;

                string userError = exceptionFeature.Error.Message;

                if (statusCode == 500)
                {
                    userError = "Ooopss. Something went wrong.";
                }

                var response = Envelope.Error(userError);

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            });
        });
    }
}
