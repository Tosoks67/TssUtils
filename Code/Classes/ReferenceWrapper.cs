using JetBrains.Annotations;

namespace TssUtils.Code.Classes;

[UsedImplicitly]
public class ReferenceWrapper<T>(T value) : IWrapper<T>
{
    public ReferenceWrapper() : this(default!)
    {
    }

    public T Value { get; set; } = value;

    public static ReferenceWrapper<T> operator <<(ReferenceWrapper<T> wrapper, T newValue)
    {
        wrapper.Value = newValue;
        return wrapper;
    }

    public void operator <<= (T newValue) => Value = newValue;

    public static implicit operator T(ReferenceWrapper<T> wrapper) => wrapper.Value;
}
