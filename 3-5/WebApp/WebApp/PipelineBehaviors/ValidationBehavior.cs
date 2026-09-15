using FluentValidation;
using MediatR;
using System.Reflection;
using WebApp.Shared;

namespace WebApp.PipelineBehaviors
{
    public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators = validators;

        public async Task<TResponse> Handle(
            TRequest request, 
            RequestHandlerDelegate<TResponse> next, 
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next(cancellationToken);

            var validationContext = new ValidationContext<TRequest>(request);

            var errors = (await Task.WhenAll(_validators
                .Select(v => v.ValidateAsync(validationContext))))
                .SelectMany(static vr => vr.Errors)
                .Where(static vf => vf is not null)
                .ToArray();

            if (errors.Length != 0)
            {
                var responseType = typeof(TResponse);
                var responseTypeDefinition = responseType.IsGenericType
                    ? responseType.GetGenericTypeDefinition()
                    : responseType;

                if (responseTypeDefinition != typeof(Result)
                    && responseTypeDefinition != typeof(DataResult<>))
                    throw new ValidationException(errors);

                var failureMethod = responseType.GetMethod("Failure", BindingFlags.Public | BindingFlags.Static)!;
                var errorMessage = string.Join(", ", errors);

                return (TResponse)failureMethod.Invoke(null, [errorMessage])!;
            }

            return await next(cancellationToken);
        }
    }
}
