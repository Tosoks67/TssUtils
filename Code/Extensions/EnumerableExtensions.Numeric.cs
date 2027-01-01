using System.Diagnostics.CodeAnalysis;

namespace TssUtils.Code.Extensions;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
[SuppressMessage("ReSharper", "UnusedMember.Global")]
public static partial class EnumerableExtensions
{
    extension<T>(IEnumerable<T> enumerable)
    {
        public byte Sum(Func<T, byte> selector) => enumerable.Select(selector).Sum();
        public byte? Sum(Func<T, byte?> selector) => enumerable.Select(selector).Sum();
        public sbyte Sum(Func<T, sbyte> selector) => enumerable.Select(selector).Sum();
        public sbyte? Sum(Func<T, sbyte?> selector) => enumerable.Select(selector).Sum();
        public short Sum(Func<T, short> selector) => enumerable.Select(selector).Sum();
        public short? Sum(Func<T, short?> selector) => enumerable.Select(selector).Sum();
        public ushort Sum(Func<T, ushort> selector) => enumerable.Select(selector).Sum();
        public ushort? Sum(Func<T, ushort?> selector) => enumerable.Select(selector).Sum();
        public uint Sum(Func<T, uint> selector) => enumerable.Select(selector).Sum();
        public uint? Sum(Func<T, uint?> selector) => enumerable.Select(selector).Sum();
        public ulong Sum(Func<T, ulong> selector) => enumerable.Select(selector).Sum();
        public ulong? Sum(Func<T, ulong?> selector) => enumerable.Select(selector).Sum();

        public byte Max(Func<T, byte> selector) => enumerable.Select(selector).Max();
        public byte? Max(Func<T, byte?> selector) => enumerable.Select(selector).Max();
        public sbyte Max(Func<T, sbyte> selector) => enumerable.Select(selector).Max();
        public sbyte? Max(Func<T, sbyte?> selector) => enumerable.Select(selector).Max();
        public short Max(Func<T, short> selector) => enumerable.Select(selector).Max();
        public short? Max(Func<T, short?> selector) => enumerable.Select(selector).Max();
        public ushort Max(Func<T, ushort> selector) => enumerable.Select(selector).Max();
        public ushort? Max(Func<T, ushort?> selector) => enumerable.Select(selector).Max();
        public uint Max(Func<T, uint> selector) => enumerable.Select(selector).Max();
        public uint? Max(Func<T, uint?> selector) => enumerable.Select(selector).Max();
        public ulong Max(Func<T, ulong> selector) => enumerable.Select(selector).Max();
        public ulong? Max(Func<T, ulong?> selector) => enumerable.Select(selector).Max();

        public byte Min(Func<T, byte> selector) => enumerable.Select(selector).Min();
        public byte? Min(Func<T, byte?> selector) => enumerable.Select(selector).Min();
        public sbyte Min(Func<T, sbyte> selector) => enumerable.Select(selector).Min();
        public sbyte? Min(Func<T, sbyte?> selector) => enumerable.Select(selector).Min();
        public short Min(Func<T, short> selector) => enumerable.Select(selector).Min();
        public short? Min(Func<T, short?> selector) => enumerable.Select(selector).Min();
        public ushort Min(Func<T, ushort> selector) => enumerable.Select(selector).Min();
        public ushort? Min(Func<T, ushort?> selector) => enumerable.Select(selector).Min();
        public uint Min(Func<T, uint> selector) => enumerable.Select(selector).Min();
        public uint? Min(Func<T, uint?> selector) => enumerable.Select(selector).Min();
        public ulong Min(Func<T, ulong> selector) => enumerable.Select(selector).Min();
        public ulong? Min(Func<T, ulong?> selector) => enumerable.Select(selector).Min();
    }

    extension(IEnumerable<byte> source)
    {
        public byte Sum()
        {
            byte sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public byte Max()
        {
            byte max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public byte Min()
        {
            byte min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<byte?> source)
    {
        public byte? Sum()
        {
            byte sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public byte? Max()
        {
            byte? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public byte? Min()
        {
            byte? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }

    extension(IEnumerable<sbyte> source)
    {
        public sbyte Sum()
        {
            sbyte sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public sbyte Max()
        {
            sbyte max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public sbyte Min()
        {
            sbyte min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<sbyte?> source)
    {
        public sbyte? Sum()
        {
            sbyte sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public sbyte? Max()
        {
            sbyte? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public sbyte? Min()
        {
            sbyte? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }

    extension(IEnumerable<short> source)
    {
        public short Sum()
        {
            short sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public short Max()
        {
            short max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public short Min()
        {
            short min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<short?> source)
    {
        public short? Sum()
        {
            short sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public short? Max()
        {
            short? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public short? Min()
        {
            short? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }

    extension(IEnumerable<ushort> source)
    {
        public ushort Sum()
        {
            ushort sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public ushort Max()
        {
            ushort max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public ushort Min()
        {
            ushort min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<ushort?> source)
    {
        public ushort? Sum()
        {
            ushort sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public ushort? Max()
        {
            ushort? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public ushort? Min()
        {
            ushort? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }

    extension(IEnumerable<uint> source)
    {
        public uint Sum()
        {
            uint sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public uint Max()
        {
            uint max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public uint Min()
        {
            uint min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<uint?> source)
    {
        public uint? Sum()
        {
            uint sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public uint? Max()
        {
            uint? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public uint? Min()
        {
            uint? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }

    extension(IEnumerable<ulong> source)
    {
        public ulong Sum()
        {
            ulong sum = 0;
            foreach (var num in source)
                checked
                {
                    sum += num;
                }

            return sum;
        }

        public ulong Max()
        {
            ulong max = 0;
            var maxSet = false;
            foreach (var num in source)
                if (maxSet)
                {
                    if (num > max)
                        max = num;
                }
                else
                {
                    max = num;
                    maxSet = true;
                }

            return maxSet ? max : throw SequenceNoElementsEx;
        }

        public ulong Min()
        {
            ulong min = 0;
            var minSet = false;
            foreach (var num in source)
                if (minSet)
                {
                    if (num < min)
                        min = num;
                }
                else
                {
                    min = num;
                    minSet = true;
                }

            return minSet ? min : throw SequenceNoElementsEx;
        }
    }

    extension(IEnumerable<ulong?> source)
    {
        public ulong? Sum()
        {
            ulong sum = 0;
            foreach (var nullable in source)
                if (nullable.HasValue)
                    checked
                    {
                        sum += nullable.GetValueOrDefault();
                    }

            return sum;
        }

        public ulong? Max()
        {
            ulong? max = null;
            foreach (var nullable in source)
            {
                if (
                    max.HasValue
                    && (
                        nullable is not { } num
                        || max >= num
                    )
                )
                    continue;

                max = nullable;
            }

            return max;
        }

        public ulong? Min()
        {
            ulong? min = null;
            foreach (var nullable in source)
            {
                if (
                    min.HasValue
                    && (
                        nullable is not { } num
                        || min <= num
                    )
                )
                    continue;

                min = nullable;
            }

            return min;
        }
    }
}
