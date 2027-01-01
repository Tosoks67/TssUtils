using TssUtils.Code.Classes;

namespace TssUtils.Code.Extensions;

public static class MiscExtensions
{
    // ReSharper disable once ReturnTypeCanBeNotNullable
    public static T? Nullable<T>(this T obj) where T : class => obj;
    public static T? AsNullable<T>(this T obj) where T : struct => obj;

    extension<TKey, TValue>(KeyValuePair<TKey, TValue> pair)
    {
        public void Deconstruct(out TKey key, out TValue value)
        {
            key = pair.Key;
            value = pair.Value;
        }
    }

    public static string GetFancyMessage(this Exception ex) =>
        (
            ex.GetType() == typeof(Exception)
                ? string.Empty
                : $"[{ex.GetType().Format(static name => name.RemoveSuffix("Exception"))}]: "
        ) +
        ex.Message + (
            TssUtilsConfig.Debug
                ? "\n" + ex.StackTrace
                : string.Empty
        );

    extension<T>(IComparer<T> first)
    {
        public CombinedComparer<T> ThenBy(IComparer<T> second) =>
            new(first, second);

        public CombinedComparer<T> ThenBy(Func<T, T, int> func) =>
            new(first, new DelegateComparer<T>(func));
    }
}
