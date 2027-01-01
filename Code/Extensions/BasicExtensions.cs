using System.Text;

namespace TssUtils.Code.Extensions;

public static class BasicExtensions
{
    extension(byte num)
    {
        public bool IsInRange(byte minInclusive, byte maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(sbyte num)
    {
        public bool IsInRange(sbyte minInclusive, sbyte maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(short num)
    {
        public bool IsInRange(short minInclusive, short maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(ushort num)
    {
        public bool IsInRange(ushort minInclusive, ushort maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(int num)
    {
        public bool IsInRange(int minInclusive, int maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(uint num)
    {
        public bool IsInRange(uint minInclusive, uint maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(long num)
    {
        public bool IsInRange(long minInclusive, long maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(ulong num)
    {
        public bool IsInRange(ulong minInclusive, ulong maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(float num)
    {
        public bool IsInRange(float minInclusive, float maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(double num)
    {
        public bool IsInRange(double minInclusive, double maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(decimal num)
    {
        public bool IsInRange(decimal minInclusive, decimal maxInclusive)
        {
            if (minInclusive > maxInclusive)
                return maxInclusive <= num && num <= minInclusive;
            return minInclusive <= num && num <= maxInclusive;
        }
    }

    extension(string str)
    {
        public string Repeat(int count) => string.Concat(Enumerable.Repeat(str, count));

        public string RemoveSuffix(string suffix) =>
            str.EndsWith(suffix, StringComparison.Ordinal)
                ? str[..^suffix.Length]
                : str;

        public string RemovePrefix(string prefix) =>
            str.StartsWith(prefix, StringComparison.Ordinal)
                ? str[prefix.Length..]
                : str;

        public string ToSpaced(bool lowercase = false)
        {
            if (str.IsEmpty())
                return string.Empty;

            var result = new StringBuilder();

            result.Append(
                lowercase
                    ? char.ToLower(str[0])
                    : char.ToUpper(str[0])
            );

            for (var i = 1; i < str.Length; i++)
            {
                var c = str[i];

                if (char.IsLower(c) || (char.IsDigit(c) && char.IsDigit(str[i - 1])))
                {
                    result.Append(c);
                    continue;
                }

                if (!char.IsLetter(c))
                {
                    result
                        .Append(' ')
                        .Append(c);
                    continue;
                }

                result
                    .Append(' ')
                    .Append(
                        lowercase
                            ? char.ToLower(c)
                            : char.ToUpper(c)
                    );
            }

            return result.ToString();
        }

        /// <summary>
        ///     Strips every non-uppercase character from the string
        ///     e.g. <c>GetCurrentName</c> and <c>GetChannelNormalized</c>
        ///     would both produce <c>GCN</c> since these are the only uppercase
        ///     characters in those names
        /// </summary>
        /// <returns>The string without any non-uppercase letters</returns>
        public string OnlyUppercase() => string.Concat(str.Where(char.IsUpper));

        public string GetInitials(int amount = 2)
        {
            if (amount <= 0 || str.IsEmpty())
                return string.Empty;

            return string.Concat(
                str
                    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                    .Take(amount)
                    .Select(static word => char.ToUpper(word[0]))
            );
        }

        public string Replace(HashSet<char> charsToReplace, char charToReplaceWith)
        {
            return string.Concat(
                str.Select(c =>
                    charsToReplace.Contains(c)
                        ? charToReplaceWith
                        : c
                )
            );
        }

        public string Limit(int limit)
        {
            var result = str[..Math.Min(limit, str.Length)];

            if (
                result.Length > 0
                && char.IsHighSurrogate(result[^1])
            )
                result = result[..^1];

            return result;
        }
    }

    extension(string? str)
    {
        public string IfHasValueAdd(string addStr, bool before = false)
        {
            addStr = string.IsNullOrWhiteSpace(str)
                ? string.Empty
                : addStr;
            if (before)
                return addStr + str;
            return str + addStr;
        }

        public string ValueOr(string orStr) =>
            string.IsNullOrWhiteSpace(str)
                ? orStr
                : str!;

        public bool IsEmpty() => string.IsNullOrEmpty(str);

        public bool IsEmptyOrWhitespace() => string.IsNullOrWhiteSpace(str);
    }
}
