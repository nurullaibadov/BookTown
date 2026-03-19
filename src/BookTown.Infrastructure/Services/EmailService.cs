using BookTown.Application.Interfaces.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace BookTown.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_settings.SmtpUser, _settings.SmtpPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task SendPasswordResetEmailAsync(string to, string resetLink)
    {
        var body = $@"
        <html><body>
        <h2>Şifre Sıfırlama</h2>
        <p>Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayın:</p>
        <a href='{resetLink}' style='background:#2563eb;color:white;padding:12px 24px;border-radius:6px;text-decoration:none;'>Şifremi Sıfırla</a>
        <p>Bu bağlantı 1 saat geçerlidir.</p>
        <p>Eğer bu isteği siz yapmadıysanız bu e-postayı görmezden gelebilirsiniz.</p>
        </body></html>";

        await SendEmailAsync(to, "BookTown - Şifre Sıfırlama", body);
    }

    public async Task SendEmailConfirmationAsync(string to, string confirmLink)
    {
        var body = $@"
        <html><body>
        <h2>E-posta Onayı</h2>
        <p>BookTown'a hoş geldiniz! E-posta adresinizi onaylamak için tıklayın:</p>
        <a href='{confirmLink}' style='background:#16a34a;color:white;padding:12px 24px;border-radius:6px;text-decoration:none;'>E-postamı Onayla</a>
        </body></html>";

        await SendEmailAsync(to, "BookTown - E-posta Onayı", body);
    }

    public async Task SendOrderConfirmationEmailAsync(string to, string orderNumber, decimal totalAmount)
    {
        var body = $@"
        <html><body>
        <h2>Siparişiniz Alındı!</h2>
        <p>Sipariş Numarası: <strong>{orderNumber}</strong></p>
        <p>Toplam Tutar: <strong>{totalAmount:C2} TL</strong></p>
        <p>Siparişiniz en kısa sürede kargoya verilecektir. Teşekkürler!</p>
        </body></html>";

        await SendEmailAsync(to, $"BookTown - Sipariş Onayı #{orderNumber}", body);
    }
}
