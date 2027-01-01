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
        /// <summary>
        ///     Repeats <paramref name="str" /> <paramref name="count" /> times
        /// </summary>
        /// <param name="count">The number of repetitions.</param>
        /// <returns><paramref name="str" /> repeated <paramref name="count" /> times</returns>
        /// <example>
        ///     <code>
        ///         "* *".Repeat(3); // "* ** ** *"
        ///     </code>
        /// </example>
        public string Repeat(int count) => string.Concat(Enumerable.Repeat(str, count));

        /// <summary>
        ///     Removes <paramref name="suffix" /> from <paramref name="str" />'s end if present
        /// </summary>
        /// <param name="suffix">The suffix to remove</param>
        /// <returns>
        ///     <paramref name="str" /> without the trailing suffix if found at the end, otherwise <paramref name="str" />
        /// </returns>
        public string RemoveSuffix(string suffix) =>
            str.EndsWith(suffix, StringComparison.Ordinal)
                ? str[..^suffix.Length]
                : str;

        /// <summary>
        ///     Removes <paramref name="prefix" /> from <paramref name="str" />'s beginning if present
        /// </summary>
        /// <param name="prefix">The prefix to remove</param>
        /// <returns>
        ///     <paramref name="str" /> without the leading prefix if found at the beginning, otherwise <paramref name="str" />
        /// </returns>
        public string RemovePrefix(string prefix) =>
            str.StartsWith(prefix, StringComparison.Ordinal)
                ? str[prefix.Length..]
                : str;

        /// <summary>
        ///     Converts camelCase and PascalCase strings into space-separated words
        /// </summary>
        /// <param name="lowercase">
        ///     Whether to lowercase the first character of each word instead of uppercasing it
        /// </param>
        /// <returns>The converted string with spaces separating its words</returns>
        /// <example>
        ///     <code>
        ///         "helloWorld".ToSpaced(); // "Hello World"
        ///         "HelloWorld".ToSpaced(true); // "hello world"
        ///         "first12Chars".ToSpaced(); // "First 12 Chars"
        ///     </code>
        /// </example>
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

        /// <summary>
        ///     Extracts the initials of the first specified number of words
        /// </summary>
        /// <param name="amount">The maximum number of initials to retrieve</param>
        /// <returns>The uppercase initials concatenated into a single string</returns>
        /// <example>
        ///     <code>
        ///         "John Doe".GetInitials(); // "JD"
        ///         "john michael doe".GetInitials(3); // "JMD"
        ///         "Hello World".GetInitials(1); // "H"
        ///         "Hello World".GetInitials(0); // ""
        ///     </code>
        /// </example>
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

        /// <summary>
        ///     Replaces every occurence of a character from
        ///     <paramref name="charsToReplace" /> with <paramref name="charToReplaceWith" />
        /// </summary>
        /// <param name="charsToReplace">The characters to replace</param>
        /// <param name="charToReplaceWith">The character to replace matching characters with</param>
        /// <returns>
        ///     <paramref name="str" /> with all matching characters replaced by
        ///     <paramref name="charToReplaceWith" />
        /// </returns>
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

        /// <summary>
        ///     Limits the length of <paramref name="str" /> to <paramref name="limit" /> characters.
        ///     If the resulting string ends with a high surrogate, that character is removed
        ///     to prevent splitting a surrogate pair.
        /// </summary>
        /// <param name="limit">The maximum length of the resulting string</param>
        /// <returns>
        ///     The limited string, or <paramref name="str" /> if its length didn't exceed <paramref name="limit" />
        /// </returns>
        /// <remarks>
        ///     This method also allocates a new string if the length didn't exceed <paramref name="limit" />
        ///     but the last character was a high surrogate
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     If <paramref name="limit" /> is negative
        /// </exception>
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
