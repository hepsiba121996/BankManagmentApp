namespace BankManagement.IServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toemail,string subject, string body);
    }
}
