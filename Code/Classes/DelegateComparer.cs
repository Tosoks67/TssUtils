namespace TssUtils.Code.Classes;

public class DelegateComparer<T>(Func<T, T, int> func) : IComparer<T>
{
    // if func is null then it just throws NullReferenceException
    // so no point in making a check with ArgumentNullException
    public int Compare(T x, T y) => func(x, y);
}
