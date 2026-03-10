using AutoMapper;
using FluentValidation;
using StudentEnrollment.Api.DTO.Student;
using StudentEnrollment.Api.Services;
using StudentEnrollment.Data;
using StudentEnrollment.Data.Interfaces;
namespace StudentEnrollment.Api.EndPoints;

public static class StudentEndpoints
{
    public static void MapStudentEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Student").WithTags(nameof(Student));

        group.MapGet("/", async (IStudentRepository repo, IMapper mapper) =>
        {
            var enrollments = await repo.GetAllAsync();
            var data = mapper.Map<List<Student_DTO>>(enrollments);
            return data;
        })
        .WithTags(nameof(Student))
        .WithName("GetAllStudents")
        .Produces<List<Student_DTO>>(StatusCodes.Status200OK);

        group.MapGet("/{id}", async (int id, IStudentRepository repo, IMapper mapper) =>
        {
            return await repo.GetEntityAsync(id)
                is Student model
                    ? Results.Ok(mapper.Map<Student_DTO>(model))
                    : Results.NotFound();
        })
        .WithTags(nameof(Student))
        .WithName("GetStudentById")
        .Produces<Student_DTO>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/GetDetails/{id}", async (int id, IStudentRepository repo, IMapper mapper) =>
        {
            return await repo.GetEntityAsync(id)
                is Student model
                    ? Results.Ok(mapper.Map<StudentDetails_DTO>(model))
                    : Results.NotFound();
        })
        .WithTags(nameof(Student))
        .WithName("GetStudentDetailsByID")
        .Produces<StudentDetails_DTO>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{id}", async (int id, Student_DTO studentDTO, IStudentRepository repo, IMapper mapper, IValidator<Student_DTO> validator, IFileUpload fileUpload) =>
        {
            var isValidResult = await validator.ValidateAsync(studentDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var foundModel = await repo.GetEntityAsync(id);
            if (foundModel == null)
            {
                return Results.NotFound();
            }

            mapper.Map(studentDTO, foundModel);

            if(studentDTO.ProfilePicture != null)
            {
                foundModel.Picture = fileUpload.UploadFile(studentDTO.ProfilePicture, studentDTO.OriginalFileName);
            }

            await repo.UpdateAsync(foundModel);
            return Results.NoContent();
        })
        .WithTags(nameof(Student))
        .WithName("UpdateStudent")
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status204NoContent);

        group.MapPost("/", async (Student_DTO studentDTO, IStudentRepository repo, IMapper mapper, IValidator<Student_DTO> validator, IFileUpload fileUpload) =>
        {
            var isValidResult = await validator.ValidateAsync(studentDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }

            var student = mapper.Map<Student>(studentDTO);

            student.Picture = fileUpload.UploadFile(studentDTO.ProfilePicture, studentDTO.OriginalFileName);

            await repo.AddAsync(student);
            return TypedResults.Created($"/api/Enrollment/{student.ID}", studentDTO);
        })
        .WithTags(nameof(Student))
        .WithName("CreateStudent")
        .WithOpenApi()
        .Produces(StatusCodes.Status201Created);

        group.MapDelete("/{id}", async (int id, IStudentRepository repo) =>
        {
            return await repo.DeleteAsync(id) ? Results.NoContent() : Results.NotFound();
        })
        .WithTags(nameof(Student))
        .WithName("DeleteStudents")
        .WithOpenApi()
        .Produces<Student>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);
    }
}
