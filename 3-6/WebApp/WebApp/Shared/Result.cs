using System.Diagnostics.CodeAnalysis;

namespace WebApp.Shared
{
    public readonly struct Result
    {
        [MemberNotNullWhen(false, nameof(IsSuccessfull))]
        public string? ErrorMessage { get; }

        public bool IsSuccessfull => ErrorMessage is null;

        private Result(string? errorMessage = null)
            => ErrorMessage = errorMessage;

        public static Result Success()
            => new();

        public static Result Failure(string errorMessage)
            => new(errorMessage);

        public static implicit operator bool(Result result)
            => result.IsSuccessfull;
    }
}
