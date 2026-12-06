using System.Net.Mail;
using System.Text;
using FluentValidation;
using Microsoft.Extensions.Options;
using OxyKit.Mail.Common.Configuration;
using OxyKit.Mail.Contracts;

namespace OxyKit.Mail.Features.Email;

/// <summary>
/// Validator for <see cref="SendEmailRequest"/>.
/// </summary>
public class SendEmailRequestValidator : AbstractValidator<SendEmailRequest>
{
    public SendEmailRequestValidator(IOptions<RequestLimitsSettings> limits)
    {
        var settings = limits.Value;
        var maxBodyBytes = Math.Max(1024, settings.MaxEmailBodySize);

        RuleFor(x => x.To).NotEmpty().EmailAddress().WithName(nameof(SendEmailRequest.To));

        RuleFor(x => x.Cc)
            .Must(BeEmptyOrValidEmailList)
            .WithMessage("Cc must be a comma-separated list of email addresses.")
            .WithName(nameof(SendEmailRequest.Cc));

        RuleFor(x => x.Bcc)
            .Must(BeEmptyOrValidEmailList)
            .WithMessage("Bcc must be a comma-separated list of email addresses.")
            .WithName(nameof(SendEmailRequest.Bcc));

        RuleFor(x => x.Subject)
            .Must(s => s is null || (!s.Contains('\r') && !s.Contains('\n')))
            .WithMessage("Subject must be a single line.")
            .WithName(nameof(SendEmailRequest.Subject));

        When(
            x => string.IsNullOrWhiteSpace(x.TemplateId),
            () =>
            {
                RuleFor(x => x.Subject).NotEmpty().WithName(nameof(SendEmailRequest.Subject));
                RuleFor(x => x.Body).NotEmpty().WithName(nameof(SendEmailRequest.Body));
                RuleFor(x => x.Body)
                    .Must(b => Encoding.UTF8.GetByteCount(b ?? "") <= maxBodyBytes)
                    .WithMessage(
                        $"Body exceeds the maximum size of {maxBodyBytes:N0} bytes."
                    )
                    .WithName(nameof(SendEmailRequest.Body));
            }
        );

        When(
            x => !string.IsNullOrWhiteSpace(x.TemplateId),
            () =>
            {
                RuleFor(x => x.TemplateId)
                    .Matches("^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$")
                    .WithName(nameof(SendEmailRequest.TemplateId));
                RuleFor(x => x.Data)
                    .NotNull()
                    .WithMessage("Field 'data' is required when templateId is set.")
                    .WithName(nameof(SendEmailRequest.Data));
            }
        );
    }

    private static bool BeEmptyOrValidEmailList(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return true;

        foreach (
            var part in value.Split(
                ',',
                StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries
            )
        )
        {
            if (!IsValidEmail(part))
                return false;
        }

        return true;
    }

    private static bool IsValidEmail(string address)
    {
        try
        {
            _ = new MailAddress(address);
            return address.Contains('@', StringComparison.Ordinal);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
