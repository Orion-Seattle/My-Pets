namespace MP.Common.Templates;

public static class AuthEmails
{
    private const string ConfirmEmailEndpoint = "api/auth/confirm-email";
    private const string BrandName = "My Pets";

    private static string BuildConfirmationLink(string baseUrl, Guid userId, Guid token)
    {
        return $"{baseUrl.TrimEnd('/')}/{ConfirmEmailEndpoint}?userId={userId}&token={token}";
    }

    public static (string Subject, string Body) GetConfirm(string username, string baseUrl, Guid userId, Guid token)
    {
        var confirmationLink = BuildConfirmationLink(baseUrl, userId, token);

        var subject = $"Confirm your registration - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <h2>Welcome to {BrandName}, {username}!</h2>
                <p>Please confirm your email address by clicking the button below:</p>
                <a href='{confirmationLink}' style='display: inline-block; background: #6366f1; color: #fff; text-decoration: none; padding: 10px 20px; border-radius: 5px; font-weight: bold; margin-top: 15px;'>Confirm Email</a>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetResendConfirm(string username, string baseUrl, Guid userId, Guid token)
    {
        var confirmationLink = BuildConfirmationLink(baseUrl, userId, token);

        var subject = $"Resend: Confirm your registration - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <h2>Hello again, {username}!</h2>
                <p>Your previous confirmation link has expired. Here is a new one.</p>
                <p>Please confirm your email address by clicking the button below (valid for 20 minutes):</p>
                <a href='{confirmationLink}' style='display: inline-block; background: #6366f1; color: #fff; text-decoration: none; padding: 10px 20px; border-radius: 5px; font-weight: bold; margin-top: 15px;'>Confirm Email</a>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetPasswordChanged(string username)
    {
        var subject = $"Security Alert: Password Changed - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{username}</strong>,</p>
                <p>Your password for {BrandName} was successfully changed just now.</p>
                <p>If you did not request this change, please contact support immediately.</p>
            </div>";

        return (subject, body);
    }
}