using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using StudentEnrollment.Api.DTO.Authentication;
using StudentEnrollment.Api.DTO.Course;
using StudentEnrollment.Data;
using StudentEnrollment.Data.Interfaces;
namespace StudentEnrollment.Api.EndPoints;

public static class CourseEndpoints
{
    public static void MapCourseEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Course").WithTags(nameof(Course));

        group.MapGet("/", async (ICourseRepository repo, IMapper mapper) =>
        {
            var courses = await repo.GetAllAsync();
            var data = mapper.Map<List<Course_DTO>>(courses);
            return data;
        })
        .WithName("GetAllCourses")
        .Produces<List<Course>>(StatusCodes.Status200OK);

        group.MapGet("/{id}", async (int id, ICourseRepository repo, IMapper mapper) =>
        {
            return await repo.GetEntityAsync(id)
                is Course model
                    ? Results.Ok(mapper.Map<Course_DTO>(model))
                    : Results.NotFound();
        })
        .WithTags(nameof(Course))
        .WithName("GetCourseById")
        .Produces<Course_DTO>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/GetStudents/{id}", async (int id, ICourseRepository repo, IMapper mapper) =>
        {
            return await repo.GetStudentList(id)
                is Course model
                    ? Results.Ok(mapper.Map<CourseDetails_DTO>(model))
                    : Results.NotFound();
        })
        .WithTags(nameof(Course))
        .WithName("GetCourseDetailsByID")
        .Produces<CourseDetails_DTO>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id}", async  (int id, Course_DTO courseDTO, ICourseRepository repo, IMapper mapper, IValidator<Course_DTO> validator) =>
        {
            var isValidResult = await validator.ValidateAsync(courseDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var foundModel = await repo.GetEntityAsync(id);
            if (foundModel is null)
            {
                return Results.NotFound();
            }

            //Update Model Properties here
            mapper.Map(courseDTO, foundModel);
            await repo.UpdateAsync(foundModel);
            return Results.NoContent();
        })
        .WithTags(nameof(Course))
        .WithName("UpdateCourse")
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/", async (CreateCourse_DTO createdcourseDTO, ICourseRepository repo, IMapper mapper, IValidator<CreateCourse_DTO> validator) =>
        {
            var isValidResult = await validator.ValidateAsync(createdcourseDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var course = mapper.Map<Course>(createdcourseDTO);
            await repo.AddAsync(course);
            return Results.Created($"/api/Course/{course.ID}",course);
        })
        .WithTags(nameof(Course))
        .WithName("CreateCourse")
        .Produces<Course>(StatusCodes.Status201Created);

        group.MapDelete("/{id}", async  (int id, ICourseRepository repo) =>
        {
            return await repo.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
        })
        .WithTags(nameof(Course))
        .WithName("DeleteCourse")
        .Produces<Course>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);
    }
}
