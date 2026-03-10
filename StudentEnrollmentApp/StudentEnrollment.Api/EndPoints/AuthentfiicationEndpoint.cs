
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using StudentEnrollment.Api.DTO;
using StudentEnrollment.Api.DTO.Authentication;
using StudentEnrollment.Api.Filters;
using StudentEnrollment.Api.Services;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentEnrollment.Api.EndPoints
{
    public static class AuthentfiicationEndpoint
    {

        public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
        {

            routes.MapPost("/api/login/", async (Login_DTO loginDTO, IAuthManager authManager, IValidator<Login_DTO> validator) =>
            {
                var response = await authManager.Login(loginDTO);
                if (response == null)
                {
                    return Results.Unauthorized();
                }
                return Results.Ok(response);
            })
            .AddEndpointFilter<ValidationFilter<Login_DTO>>()
            .WithTags("Authentification")
            .WithName("Login")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);


            routes.MapPost("/api/register/", async (Register_DTO registerDTO, IAuthManager authManager, IValidator<Register_DTO> validator) =>
            {

                var response = await authManager.Register(registerDTO);
                if (!response.Any())
                {
                    return Results.Ok();
                }

                var errors = new List<ErrorResponse_DTO>();
                foreach (var error in response)
                {
                    errors.Add(new ErrorResponse_DTO
                    {
                        Code = error.Code,
                        Description = error.Description
                    });
                }
                return Results.BadRequest(errors);
            })
            .AddEndpointFilter<ValidationFilter<Register_DTO>>()
            .WithTags("Authentification")
            .WithName("Register")
            .Produces(StatusCodes.Status400BadRequest);
        }
    }
    
}
