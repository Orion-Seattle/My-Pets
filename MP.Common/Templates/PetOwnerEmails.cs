using System;
using System.Collections.Generic;
using System.Text;

namespace MP.Common.Templates;

public class PetOwnerEmails
{
    private const string BrandName = "My Pets";

    public static (string Subject, string Body) GetInvitationReceived(string targetUsername, string inviterUsername, string petName)
    {
        var subject = $"Invitation to Co-Own a Pet - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{targetUsername}</strong>,</p>
                <p><strong>{inviterUsername}</strong> has invited you to become a co-owner of their pet <strong>{petName}</strong> on {BrandName}.</p>
                <p>Please log in to your account to check pending invitations and accept or decline this request.</p>
            </div>";

        return (subject, body);
    }

    public static (string Subject, string Body) GetPrimaryOwnershipTransferred(string targetUsername, string petName)
    {
        var subject = $"Primary Ownership Transferred - {BrandName}";
        var body = $@"
            <div style='font-family: Arial, sans-serif; padding: 20px; color: #333;'>
                <p>Hello <strong>{targetUsername}</strong>,</p>
                <p>You have been made the primary owner of <strong>{petName}</strong>.</p>
                <p>You now have full administrative rights over this pet's profile.</p>
            </div>";

        return (subject, body);
    }
}
