using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Gora.Core.Services;

namespace Gora.Core.Models;

/// <summary>The client-facing inquiry form.</summary>
public sealed class BookingRequest
{
    [Required(ErrorMessage = "Please choose a package.")]
    public string? PackageId { get; set; }

    public HashSet<string> AddOnIds { get; set; } = [];

    [Required(ErrorMessage = "Please choose a service area.")]
    public string? ServiceAreaId { get; set; }

    [Required(ErrorMessage = "Please pick your event date."), BookableDate]
    public DateOnly? EventDate { get; set; }

    [Required(ErrorMessage = "Please choose a venue type.")]
    public string? VenueType { get; set; }

    [StringLength(200)]
    public string? VenueAddress { get; set; }

    [Required(ErrorMessage = "Please enter your name."), StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be 2 to 80 characters."), PersonName]
    public string ClientName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your mobile number."), PhilippineMobile]
    public string Phone { get; set; } = "";

    [Gmail, StringLength(120)]
    public string? Email
    {
        get => _email;
        // A blank optional field must not fail the email check.
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
    private string? _email;

    [StringLength(600, ErrorMessage = "Please keep notes under 600 characters.")]
    public string? Notes { get; set; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed partial class PhilippineMobileAttribute : ValidationAttribute
{
    public PhilippineMobileAttribute() => ErrorMessage = "Use a PH mobile number, e.g. 0917 123 4567.";

    public override bool IsValid(object? value) =>
        value is not string s || s.Length == 0 || Mobile().IsMatch(Separators().Replace(s, ""));

    [GeneratedRegex(@"^(09|\+639)\d{9}$")]
    private static partial Regex Mobile();

    [GeneratedRegex(@"[\s\-()]")]
    private static partial Regex Separators();
}

/// <summary>Accepts only @gmail.com addresses. A blank value passes; add [Required] to demand one.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed partial class GmailAttribute : ValidationAttribute
{
    public GmailAttribute() => ErrorMessage = "Use a Gmail address, e.g. juan.delacruz@gmail.com.";

    public override bool IsValid(object? value) =>
        value is not string s || s.Length == 0 || Address().IsMatch(s.Trim());

    // Letters, digits and single dots, with an optional +tag.
    [GeneratedRegex(@"^[a-z0-9]+(\.[a-z0-9]+)*(\+[a-z0-9._-]+)?@gmail\.com$", RegexOptions.IgnoreCase)]
    private static partial Regex Address();
}

/// <summary>Letters with spaces, dots, hyphens and apostrophes. Keeps links and code out of names.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed partial class PersonNameAttribute : ValidationAttribute
{
    public PersonNameAttribute() => ErrorMessage = "Please use letters only in your name.";

    public override bool IsValid(object? value) =>
        value is not string s || s.Length == 0 || Name().IsMatch(s.Trim());

    [GeneratedRegex(@"^\p{L}[\p{L}\p{M} .'’\-]*$")]
    private static partial Regex Name();
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class BookableDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateOnly date) return ValidationResult.Success;

        var clock = context.GetService(typeof(TimeProvider)) as TimeProvider ?? TimeProvider.System;
        var today = BookingRules.Today(clock);

        return BookingRules.IsBookable(date, today)
            ? ValidationResult.Success
            : new ValidationResult(BookingRules.DateMessage(today), [context.MemberName!]);
    }
}
