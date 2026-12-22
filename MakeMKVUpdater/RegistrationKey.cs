using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace MakeMKV;

public record RegistrationKey(string Key, DateTimeOffset Expires)
{
    [JsonIgnore]
    public bool HasExpired => Expires < DateTimeOffset.UtcNow;

    /// <summary>
    /// Minimum accepted key date: 2020
    /// </summary>
    private static readonly DateTimeOffset minAcceptedDate = DateTimeOffset.UnixEpoch.AddYears(50);

    /// <summary>
    /// Maximum accepted key date: 2099
    /// </summary>
    private static readonly DateTimeOffset maxAcceptedDate = new(2099, 12, 31, 0, 0, 0, TimeSpan.Zero);

    [MemberNotNull(nameof(Key))]
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Key))
        {
            throw new ValidationException("Key obtained from API is blank or empty");
        }
        //If the expiration is before 2000, there's definitely something wrong
        if (Expires <= minAcceptedDate || Expires > maxAcceptedDate)
        {
            throw new ValidationException($"Key expiration date outside of reasonable range 2020-2099. Was {Expires}");
        }
    }
}
