using System.Net;
using System.Net.Mail;

namespace LostFoundCore.Services;

// Configuración del correo saliente (se rellena desde appsettings / variables de entorno)
public class EmailSettings
{
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
    public string? SmtpUser { get; set; }      // tu_correo@gmail.com
    public string? SmtpPassword { get; set; }  // Contraseña de aplicación de Gmail (16 caracteres)
    public string FromName { get; set; } = "Lost & Found";
}

public interface IAppEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody);
}

// Envía correos usando SMTP de Gmail. Las credenciales se leen de la sección "Email".
public class EmailSender : IAppEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(IConfiguration config, ILogger<EmailSender> logger)
    {
        _settings = new EmailSettings();
        config.GetSection("Email").Bind(_settings);
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        // Si no hay credenciales configuradas, no fallamos: solo avisamos en el log.
        if (string.IsNullOrWhiteSpace(_settings.SmtpUser) || string.IsNullOrWhiteSpace(_settings.SmtpPassword))
        {
            _logger.LogWarning("Correo no configurado (Email:SmtpUser / Email:SmtpPassword). No se envió a {To}.", to);
            return;
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.SmtpUser!, _settings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(to);

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword)
        };

        await client.SendMailAsync(message);
        _logger.LogInformation("Correo enviado a {To}.", to);
    }
}
