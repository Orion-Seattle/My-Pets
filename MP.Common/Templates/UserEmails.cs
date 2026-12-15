using System;
using System.Collections.Generic;

namespace MP.Common.Templates;

public class UserEmails
{
    private const string BrandName = "My Pets";

    public static (string Subject, string Body) GetProfileUpdated(string username, List<string> changes)
    {
        var subject = $"Security Alert: Profile Updated - {BrandName}";

        var changesListHtml = changes.Count > 0
            ? "<p><strong>Updated fields:</strong></p><ul>" + string.Join("", changes.ConvertAll(c => $"<li>{c}</li>")) + "</ul>"
            : "<p>Your profile information was updated successfully.</p>";

        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{username}</strong>,</p>
                <p>Your profile details for {BrandName} were successfully modified.</p>
                {changesListHtml}
                <p>If you did not request this change, please contact support immediately.</p>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetUserSelfDeleted(string username)
    {
        var subject = $"Account Successfully Deleted - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Goodbye <strong>{username}</strong>,</p>
                <p>Your account on {BrandName} has been successfully deleted along with all your data.</p>
                <p>We hope to see you again!</p>
            </div>";

        return (subject, body);
    }
}