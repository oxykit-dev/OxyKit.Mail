using FluentValidation;
using Microsoft.Extensions.Options;
using OxyKit.Mail.Common.Configuration;
using OxyKit.Mail.Contracts;

namespace OxyKit.Mail.Features.Email;

/// <summary>
/// Validator for <see cref="AttachmentRequest"/>.
/// </summary>
public class AttachmentRequestValidator : AbstractValidator<AttachmentRequest>
{
    public AttachmentRequestValidator(IOptions<RequestLimitsSettings> limits)
    {
        var maxAttachmentBytes = Math.Max(1024, limits.Value.MaxAttachmentSize);

        RuleFor(x => x.FileName)
            .NotEmpty()
            .Must(name =>
                !string.IsNullOrWhiteSpace(name)
                && name.IndexOfAny(['/', '\\', '\0']) < 0
                && name is not "." and not ".."
            )
            .WithMessage("FileName must be a basename without path separators.")
            .WithName(nameof(AttachmentRequest.FileName));
        RuleFor(x => x.ContentType).NotEmpty().WithName(nameof(AttachmentRequest.ContentType));
        RuleFor(x => x.Content).NotNull().WithName(nameof(AttachmentRequest.Content));
        RuleFor(x => x.Content)
            .Must(c => c is not null && c.LongLength <= maxAttachmentBytes)
            .WithMessage(
                $"Attachment exceeds the maximum size of {maxAttachmentBytes:N0} bytes."
            )
            .WithName(nameof(AttachmentRequest.Content));
    }
}
