namespace WebApp.Services.Mail
{
    public interface IMailService
    {
        Task<bool> SendMessageAsync(
            string email,
            string subject, 
            string body, 
            CancellationToken cancellationToken = default);
    }
}
