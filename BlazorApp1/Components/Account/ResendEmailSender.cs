using BlazorApp1.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Resend;


namespace BlazorApp1.Components.Account
{
    internal sealed class ResendEmailSender : IEmailSender<ApplicationUser>
    {
        private readonly IResend resend;
        private readonly ILogger<ResendEmailSender> logger;

        public ResendEmailSender(IResend resend, ILogger<ResendEmailSender> logger)
        {
            this.resend = resend;
            this.logger = logger;
        }

        public Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink) =>
            SendEmailAsync(email, "Confirm your email", $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>. If you didn't request this email confirmation, you can ignore this email.");

        public Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink) =>
            SendEmailAsync(email, "Reset your password", $"Please reset your password by <a href='{resetLink}'>clicking here</a>. If you didn't request a password reset, you can ignore this email.");

        public Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode) =>
            SendEmailAsync(email, "Reset your password", $"Please reset your password using the following code: {resetCode}. If you didn't request a password reset, you can ignore this email.");

        private async Task SendEmailAsync(string email, string subject, string htmlBody)
        {
            var message = new EmailMessage
            {
                From = "onboarding@resend.dev",
                Subject = subject,
                HtmlBody = htmlBody                
            };
            message.To.Add(email);

            try
            {
                var response = await resend.EmailSendAsync(message);
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Error sending email to {Email}", email);
            }
        }
    }
}
