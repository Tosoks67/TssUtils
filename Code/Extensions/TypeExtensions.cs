using System.Collections.Immutable;
using System.Reflection;
using System.Text;

namespace TssUtils.Code.Extensions;

public static class TypeExtensions
{
    private static readonly ImmutableDictionary<string, string> BuiltinTypeKeywords =
        ImmutableDictionary.CreateRange(
            new Dictionary<string, string>
            {
                [typeof(void).Name] = "void",
                [nameof(Boolean)] = "bool",
                [nameof(Byte)] = "byte",
                [nameof(SByte)] = "sbyte",
                [nameof(Int16)] = "short",
                [nameof(UInt16)] = "ushort",
                [nameof(Int32)] = "int",
                [nameof(UInt32)] = "uint",
                [nameof(Int64)] = "long",
                [nameof(UInt64)] = "ulong",
                [nameof(Single)] = "float",
                [nameof(Double)] = "double",
                [nameof(Decimal)] = "decimal",
                [nameof(Char)] = "char",
                [nameof(String)] = "string",
                [nameof(Object)] = "object",
                [nameof(IntPtr)] = "nint",
                [nameof(UIntPtr)] = "nuint"
            }
        );

    extension(Type type)
    {
        public bool IsFloatingPointType => Type.GetTypeCode(type) switch
        {
            TypeCode.Single or
                TypeCode.Double or
                TypeCode.Decimal => true,
            _ => false
        };

        public bool IsUnsignedIntegerType => Type.GetTypeCode(type) switch
        {
            TypeCode.Byte or
                TypeCode.UInt16 or
                TypeCode.UInt32 or
                TypeCode.UInt64 => true,
            _ => false
        };

        public bool IsSignedIntegerType => Type.GetTypeCode(type) switch
        {
            TypeCode.SByte or
                TypeCode.Int16 or
                TypeCode.Int32 or
                TypeCode.Int64 => true,
            _ => false
        };

        public bool IsIntegerType => type.IsUnsignedIntegerType || type.IsSignedIntegerType;

        public bool IsNumericType => type.IsFloatingPointType || type.IsIntegerType;

        /// <summary>
        ///     Formats the name of a type, including its generic arguments
        /// </summary>
        /// <param name="formatter">
        ///     Name formatter to apply to every type name (just the names, not the whole thing).
        ///     If <see langword="null" />, type names are left unchanged.
        ///     The formatter also runs on generic parameter names
        /// </param>
        /// <returns>
        ///     The formatted representation of the type.
        /// </returns>
        /// <remarks>
        ///     For types with C# keyword aliases, the corresponding keyword is used
        ///     instead of the actual type name (e.g. <c>nuint</c> instead of
        ///     <c>UIntPtr</c> or <c>ulong</c> instead of <c>UInt64</c>).
        ///     <br />
        ///     Nested types are supported, including nested generic types;
        ///     their declaring types are formatted recursively.
        ///     <br />
        ///     This method supports pointer, array and by-ref types
        ///     including combinations of those.
        ///     <br />
        ///     It doesn't support function pointer types due to framework limitations
        /// </remarks>
        /// <example>
        ///     <code>
        ///         typeof(Dictionary&lt;string, int&gt;).Format(); // "Dictionary&lt;string, int&gt;"
        ///         typeof(List&lt;IntPtr&gt;).Format(name => name.ToUpper()); // "LIST&lt;NINT&gt;"
        ///         typeof(Int16).Format(); // "short"
        ///         typeof(Dictionary&lt;UIntPtr, Object&gt;.KeyCollection).Format(); // "Dictionary&lt;nuint, object&gt;.KeyCollection"
        ///     </code>
        /// </example>
        public string Format(Func<string, string>? formatter = null)
        {
            formatter ??= static name => name;
            var builder = new StringBuilder();

            type.FormatInner(formatter, builder);

            return builder.ToString();
        }

        private void FormatInner(Func<string, string> formatter, StringBuilder builder)
        {
            var result = type.Name;

            if (type.IsGenericParameter)
            {
                builder.Append(formatter(result));
                return;
            }

            var tickIdx = result.IndexOf('`');
            var pureNameIdx = result.IndexOfAny(stackalloc char[] { '[', '*', '&' });

            if (tickIdx >= 0)
            {
                result = result[..tickIdx] + (
                    pureNameIdx >= 0
                        ? result[pureNameIdx..]
                        : string.Empty
                );

                pureNameIdx = tickIdx;
            }

            if (pureNameIdx < 0)
                pureNameIdx = result.Length;

            var pureName = result[..pureNameIdx];
            var typeSuffix = result[pureNameIdx..];

            result = BuiltinTypeKeywords.GetValueOrDefault(
                pureName,
                pureName
            );

            var genericArguments = type
                .GetGenericArguments()
                .AsSpan();
            var declaringType = type.DeclaringType;
            var inheritedCount = 0;

            if (declaringType is not null)
            {
                inheritedCount = declaringType.GetGenericArguments().Length;
                (
                    declaringType.IsGenericTypeDefinition
                        ? declaringType.MakeGenericType([.. genericArguments[..inheritedCount]])
                        : declaringType
                ).FormatInner(formatter, builder);
                builder.Append('.');
            }

            builder.Append(formatter(result));

            var ownArgs = genericArguments[inheritedCount..];
            if (ownArgs.IsEmpty)
            {
                builder.Append(typeSuffix);
                return;
            }

            builder.Append('<');

            for (var i = 0; i < ownArgs.Length; i++)
            {
                if (i is not 0)
                    builder.Append(", ");

                ownArgs[i].FormatInner(formatter, builder);
            }

            builder.Append('>');
            builder.Append(typeSuffix);
        }

        /// <summary>
        ///     Gets an array containing every base type of <paramref name="type" />
        ///     where the first element is <paramref name="type" /> itself and the last
        ///     is the farthest parent class type (<see cref="System.Object" />)
        /// </summary>
        /// <returns>
        ///     Array of every base type of <paramref name="type" />
        ///     including <paramref name="type" /> itself
        /// </returns>
        public Type[] GetInheritanceChain()
        {
            return [.. GetChain()];

            IEnumerable<Type> GetChain()
            {
                for (
                    var current = type;
                    current is not null;
                    current = current.BaseType
                )
                    yield return current;
            }
        }
    }

    extension(PropertyInfo property)
    {
        public bool IsStatic => (property.GetMethod ?? property.SetMethod)?.IsStatic is true;
    }
}
