using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Api.DTO.Enrollment;
using StudentEnrollment.Data;
using StudentEnrollment.Data.Interfaces;

namespace StudentEnrollment.Api.EndPoints;

public static class EnrollmentEndpoints
{
    public static void MapEnrollmentEndpoints (this IEndpointRouteBuilder routes) 
    {
        var group = routes.MapGroup("/api/Enrollment").WithTags(nameof(Enrollment));

        group.MapGet("/", async (IEnrollmentRepository repo, IMapper mapper) =>
        {
            var enrollments = await repo.GetAllAsync();
            var data = mapper.Map<List<Enrollment_DTO>>(enrollments);
            return data;
        })
        .WithTags(nameof(Enrollment))
        .WithName("GetAllEnrollments")
        .Produces<List<Enrollment_DTO>>(StatusCodes.Status200OK);

        group.MapGet("/{id}", async (int id, IEnrollmentRepository repo, IMapper mapper) =>
        {
            return await repo.GetEntityAsync(id)
                is Enrollment model
                    ? Results.Ok(mapper.Map<Enrollment_DTO>(model))
                    : Results.NotFound();
        })
        .WithTags(nameof(Enrollment))
        .WithName("GetEnrollmentById")
        .Produces<Enrollment_DTO> (StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id}", async (int id, Enrollment_DTO enrollmentDTO, IEnrollmentRepository repo, IMapper mapper, IValidator<Enrollment_DTO> validator) =>
        {

            var isValidResult = await validator.ValidateAsync(enrollmentDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var foundModel = await repo.GetEntityAsync(id);
            if (foundModel == null)
            {
                return Results.NotFound();
            }

            mapper.Map(enrollmentDTO, foundModel);
            await repo.UpdateAsync(foundModel);
            return Results.NoContent();
        })
        .WithTags(nameof(Enrollment))
        .WithName("UpdateEnrollment")
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/", async (Enrollment_DTO enrollmentDTO, IEnrollmentRepository repo, IMapper mapper, IValidator<Enrollment_DTO> validator) =>
        {

            var isValidResult = await validator.ValidateAsync(enrollmentDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var enrollment = mapper.Map<Enrollment>(enrollmentDTO);
            await repo.AddAsync(enrollment);
            return TypedResults.Created($"/api/Enrollment/{enrollment.ID}", enrollment);
        })
        .WithTags(nameof(Enrollment))
        .WithName("CreateEnrollment")
        .Produces(StatusCodes.Status201Created);

        group.MapDelete("/{id}", async (int id, IEnrollmentRepository repo) =>
        {
            return await repo.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
        })
        .WithTags(nameof(Enrollment))
        .WithName("DeleteEnrollment")
        .Produces<Enrollment>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound); 
    }
}
