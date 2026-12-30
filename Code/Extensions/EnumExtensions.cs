using System.ComponentModel;
using System.Reflection;
using TssUtils.Code.Classes;
using TssUtils.Code.Classes.Results;
using TssUtils.LocalizedResources;

namespace TssUtils.Code.Extensions;

public static class EnumExtensions
{
    extension<T>(T value) where T : struct, Enum
    {
        public ushort Weight => typeof(T)
            .GetField(value.ToString())?
            .GetCustomAttribute<EnumWeightAttribute>()?
            .Weight ?? 0;

        public string[] Aliases => typeof(T)
            .GetField(value.ToString())?
            .GetCustomAttribute<EnumAliasAttribute>()?
            .Aliases.ToArray() ?? [];

        public static TryGet<T> TryGet(string str, bool ignoreCase = true, bool checkAliases = true)
        {
            if (Enum.TryParse(str, ignoreCase, out T result))
                return result;

            if (
                checkAliases
                && GetValues<T>()
                    .FirstOrNullable(flag =>
                        flag.Aliases.Contains(
                            str,
                            ignoreCase
                                ? StringComparer.OrdinalIgnoreCase
                                : StringComparer.Ordinal
                        )
                    ) is { } aliased
            )
                return aliased;

            return string.Format(LocalizedMisc.XNamedYNotFound, typeof(T).Format(), str);
        }

        public static IEnumerable<T> GetValues() => Enum.GetValues(typeof(T)).Cast<T>();

        public IEnumerable<T> GetFlags()
        {
            return value.Equals(default(T))
                ? []
                : GetValues<T>()
                    .Where(flag =>
                        !flag.Equals(default(T))
                        && value.HasFlag(flag)
                    );
        }
    }

    extension(Enum value)
    {
        public DescriptionAttribute? DescriptionAttribute => value
            .GetType()
            .GetField(value.ToString())?
            .GetCustomAttribute<DescriptionAttribute>();

        public string Description => value
                                         .DescriptionAttribute?
                                         .Description
                                     ?? string.Empty;

        public string DescriptionOrValue => value.Description.IsEmpty()
            ? value.ToString()
            : value.Description;

        public long AsLong() =>
            Enum.GetUnderlyingType(value.GetType()) == typeof(ulong)
                ? unchecked((long)Convert.ToUInt64(value))
                : Convert.ToInt64(value);
    }
}
