using System.Threading.Channels;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task5;

public record ConfirmationMail(string Name, string Email, string Link);

public record SmtpOptions(string Host, string From, int Port = 587, string? User = null, string Password = "");

public class MailSender(Channel<ConfirmationMail> queue, IConfiguration config, ILogger<MailSender> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        await foreach (var mail in queue.Reader.ReadAllAsync(stop))
        {
            try
            {
                await Send(mail, stop);
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogError(e, "Confirmation e-mail to {Email} was not sent", mail.Email);
            }
        }
    }

    private async Task Send(ConfirmationMail mail, CancellationToken stop)
    {
        var smtp = config.GetSection("Smtp").Get<SmtpOptions>();
        if (smtp is null)
        {
            log.LogWarning("SMTP is not configured. Confirmation link for {Email}: {Link}", mail.Email, mail.Link);
            return;
        }

        var message = new MimeMessage
        {
            Subject = "Confirm your e-mail",
            Body = new TextPart("plain")
            {
                Text = $"Hello {mail.Name},\n\nOpen this link to confirm your e-mail:\n{mail.Link}\n\nIf you didn't register, ignore this message."
            }
        };
        message.From.Add(new MailboxAddress("User Management", smtp.From));
        message.To.Add(new MailboxAddress(mail.Name, mail.Email));

        using var client = new SmtpClient { Timeout = 20_000 };
        await client.ConnectAsync(smtp.Host, smtp.Port, smtp.User is null ? SecureSocketOptions.None : SecureSocketOptions.StartTls, stop);
        if (smtp.User is not null)
            await client.AuthenticateAsync(smtp.User, smtp.Password, stop);
        await client.SendAsync(new SendRequest(message), stop);
        await client.DisconnectAsync(true, stop);
    }
}
