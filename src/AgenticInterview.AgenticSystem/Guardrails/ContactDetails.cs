using System.Text.RegularExpressions;

namespace AgenticInterview.AgenticSystem.Guardrails;

/// <summary>Removes what an interviewer does not need to know before a resume is sent to an AI provider.</summary>
public static partial class ContactDetails
{
    private const string Removed = "[removed]";

    public static string Remove(string text) =>
        PhoneNumber().Replace(WebAddress().Replace(EmailAddress().Replace(text, Removed), Removed), Removed);

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(\.[\w-]+)+")]
    private static partial Regex EmailAddress();

    [GeneratedRegex(@"\b(https?://|www\.|linkedin\.com/|github\.com/)\S+", RegexOptions.IgnoreCase)]
    private static partial Regex WebAddress();

    // International, national with a leading zero, or in groups. Periods such as "2018 - 2023" are not phone numbers.
    [GeneratedRegex(@"(?<![\w.])(\+\d[\d\s().-]{7,}\d|\(?0\d[\d\s()./-]{6,}\d|\(?\d{3}\)?[\s.-]\d{3}[\s.-]\d{4})(?!\w)")]
    private static partial Regex PhoneNumber();
}
