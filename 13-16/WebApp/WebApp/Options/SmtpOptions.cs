namespace WebApp.Options
{
    public sealed class SmtpOptions
    {
        public string Server { get; init; } = default!;
        public int Port { get; init; }
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
    }
}
