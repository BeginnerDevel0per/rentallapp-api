using Microsoft.AspNetCore.Diagnostics;
using RentallApp.Service.Exceptions;
using RentallApp.Shared.DTOs;
using System.Text.Json;

namespace RentallApp.Api.MiddleWares
{
    public static class UseCustomExceptionHandler
    {
        public static void UseCustomException(this IApplicationBuilder app)

        {
            app.UseExceptionHandler(config =>
            {
                config.Run(async context =>
                {
                    //hatanın hangi türde fırlatılacağı
                    context.Response.ContentType = "application/json";
                    //hatayı yakalıyoruz
                    var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();

                    var statusCode = 500;
                    //default olarak 500 hatası dönüyorum eğer exceptionFeature benim çağırdığım ClientSideException ise 404 dönecek.
                    if (exceptionFeature.Error is ClientSideException)
                    {
                        statusCode = 400;
                    }
                    if (exceptionFeature.Error is ForbiddenException)
                    {
                        statusCode = 403;
                    }
                    if (exceptionFeature.Error is UnauthorizedAccessException)
                    {
                        statusCode = 401;
                    }
                    context.Response.StatusCode = statusCode;
                    //sonucu aşağıda kendi ouşturduğum  CustomResponseDto() nesnem ile döndürüyorum.
                    var response = CustomResponseDto.FailResponse(exceptionFeature.Error.Message);
                    await context.Response.WriteAsync(JsonSerializer.Serialize(response));

                });
            });


        }
    }
}
