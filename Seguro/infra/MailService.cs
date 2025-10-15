using FluentEmail.Core;

namespace Seguro.infra
{
    public class MailService
    {
        private readonly IFluentEmail _fluentEmail;

        public MailService(IFluentEmail fluentEmail) => _fluentEmail = fluentEmail;

        public async Task SendMail(string to, string subject, string body)
        {
            await _fluentEmail
                .To(to)
                .Subject(subject)
                .Body(body)
                .SendAsync();
        }
    }
}
