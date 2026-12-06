namespace TssUtils.Code.Classes;

public class ReferenceWrapper<T>(T value = default!) : IWrapper<T>
{
    public T Value { get; set; } = value;

    public void operator &= (T newValue) => Value = newValue;
    public static implicit operator T(ReferenceWrapper<T> wrapper) => wrapper.Value;
}
