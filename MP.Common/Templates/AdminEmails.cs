using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.Templates;

public class AdminEmails
{
    public static (string Subject, string Body) GetRoleChanged(string username, string newRole)
    {
        var subject = "Account Update: Role Changed - My Pets";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{username}</strong>,</p>
                <p>An administrator has changed your account role in <strong>My Pets</strong> to: <strong>{newRole}</strong>.</p>
                <p>Please log in again to see your updated permissions.</p>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetUserDeleted(string username)
    {
        var subject = "Account Deleted - My Pets";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{username}</strong>,</p>
                <p>We regret to inform you that your account on <strong>My Pets</strong> has been deleted by an administrator.</p>
                <p>If you believe this was a mistake, please contact support.</p>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetPetProfileDeleted(string username, string petName)
    {
        var subject = "Pet Profile Removed by Administrator - My Pets";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{username}</strong>,</p>
                <p>We are writing to inform you that an administrator has removed the profile of your pet <strong>{petName}</strong> from <strong>My Pets</strong>.</p>
                <p>If you have any questions or believe this was a mistake, please contact our support team.</p>
            </div>";

        return (subject, body);
    }
}