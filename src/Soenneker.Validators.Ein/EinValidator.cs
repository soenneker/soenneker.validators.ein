using Microsoft.Extensions.Logging;
using Soenneker.Extensions.Char;
using Soenneker.Validators.Ein.Abstract;
using System;

namespace Soenneker.Validators.Ein;

/// <inheritdoc cref="IEinValidator" />
public sealed class EinValidator : Validator.Validator, IEinValidator
{
    public EinValidator(ILogger<EinValidator> logger) : base(logger)
    {
    }

    public bool Validate(string? ein)
    {
        ReadOnlySpan<char> s = ein;
        if (s.Length != 9 && (s.Length != 10 || s[2] != '-'))
            return false;

        if (!char.IsAsciiDigit(s[0]) || !char.IsAsciiDigit(s[1]) || !IsValidPrefix((s[0] - '0') * 10 + s[1] - '0'))
            return false;

        // Both forms end with seven digits, including Unicode decimal digits.
        foreach (char digit in s[^7..])
        {
            if (!digit.IsDigitFast())
                return false;
        }

        return true;
    }

    private static bool IsValidPrefix(int prefix)
    {
        return prefix is >= 1 and <= 6 or >= 10 and <= 12 or >= 20 and <= 27 or >= 30 and <= 34
            or >= 36 and <= 65 or >= 70 and <= 73 or >= 80 and <= 88 or >= 90 and <= 99;
    }
}
