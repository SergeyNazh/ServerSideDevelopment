using System.Diagnostics.CodeAnalysis;

namespace WebApp.Shared
{
    public readonly struct DataResult<TData>
    {
        [MemberNotNullWhen(true, nameof(IsSuccessfull))]
        public TData? Data { get; }

        [MemberNotNullWhen(false, nameof(IsSuccessfull))]
        public string? ErrorMessage { get; }

        public bool IsSuccessfull => ErrorMessage is null;

        private DataResult(TData? result, string? errorMessage = null)
            => (Data, ErrorMessage) = (result, errorMessage);

        public static DataResult<TData> Success(TData result)
            => new(result);

        public static DataResult<TData> Failure(string errorMessage)
            => new(default, errorMessage);

        public static implicit operator DataResult<TData>(TData data)
            => new(data);

        public static implicit operator bool(DataResult<TData> result)
            => result.IsSuccessfull;
    }
}
