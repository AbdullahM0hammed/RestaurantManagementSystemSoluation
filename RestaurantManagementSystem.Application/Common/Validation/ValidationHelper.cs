using FluentValidation;
using RestaurantManagementSystem.Application.Common.Exceptions;

namespace RestaurantManagementSystem.Application.Common.Validation
{

    public static class ValidationHelper
    {
        public static async Task ValidateRequestAsync<TRequest>(
            IValidator<TRequest> validator,
            TRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);

            if (result.IsValid)
                return;

            var errors = result.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            throw new ApplicationValidationException(errors);
        }
    }
}
