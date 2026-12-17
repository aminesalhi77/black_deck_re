namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
public sealed class NotNullWhenAttribute : Attribute
{
	private readonly bool ReturnValue;

	public NotNullWhenAttribute(bool returnValue)
	{
	}
}
