namespace ERP.Domain.Common;

public abstract class Enumeration<TEnum> where TEnum : struct
{
    public TEnum Value { get; }
    public string Name { get; }
    protected Enumeration(TEnum value, string name) { Value = value; Name = name; }
    public override string ToString() => Name;
}
