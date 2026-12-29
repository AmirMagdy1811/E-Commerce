namespace E_Commerce.Services
{
    public interface IEmailService
    {
        Task  SendEmailAsync(string to , string Subject , string body , CancellationToken cancellation = default);
    }
}
