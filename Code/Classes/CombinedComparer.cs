namespace TssUtils.Code.Classes;

public class CombinedComparer<T>(IComparer<T> first, IComparer<T> second) : IComparer<T>
{
    public int Compare(T x, T y)
    {
        var firstResult = first.Compare(x, y);
        return firstResult is not 0
            ? firstResult
            : second.Compare(x, y);
    }
}
