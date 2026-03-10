using FluentValidation;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using StudentEnrollment.Api.DTO.Authentication;

namespace StudentEnrollment.Api.Filters
{
    public class ValidationFilter<T> : IEndpointFilter where T : class
    {
        private readonly IValidator<T> _validator;
        public ValidationFilter(IValidator<T> validator) 
        {
            this._validator = validator;
        }
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var objectDTO = context.GetArgument<T>(0);

            var isValidResult = await _validator.ValidateAsync(objectDTO);
            if (!isValidResult.IsValid)
            {
                return Results.BadRequest(isValidResult.ToDictionary());
            }
            var result = await next(context);

            return result;
        }


    }
}
