using System.Collections.Immutable;
using System.Data;
using System.Reflection;
using TssUtils.LocalizedResources;

namespace TssUtils.Code.Classes;

[AttributeUsage(AttributeTargets.Field)]
public class EnumAliasAttribute(params string[] aliases) : Attribute
{
    public ImmutableArray<string> Aliases { get; } = [.. aliases];

    [VerifyMethod]
    private static void VerifyEnumAliases(Assembly assembly)
    {
        foreach (var t in assembly
                     .GetTypes()
                     .Where(static t => t.IsEnum))
        {
            Dictionary<string, FieldInfo> enumeratedAliases = [];
            foreach (var field in t.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var aliases = field
                    .GetCustomAttribute<EnumAliasAttribute>()?
                    .Aliases ?? [];

                foreach (var alias in aliases)
                {
                    if (enumeratedAliases.TryGetValue(alias, out var existing))
                        throw new DuplicateNameException(
                            string.Format(
                                LocalizedMisc.XEnumsYAndZShareSameAliasA,
                                t,
                                field.Name,
                                existing.Name,
                                alias
                            )
                        );
                    enumeratedAliases.Add(alias, field);
                }
            }
        }
    }
}
