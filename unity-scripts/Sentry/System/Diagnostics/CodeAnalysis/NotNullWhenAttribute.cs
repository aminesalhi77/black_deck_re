namespace System.Diagnostics.CodeAnalysis;

[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class NotNullWhenAttribute : Attribute
{
	private readonly bool ReturnValue;

	public NotNullWhenAttribute(bool returnValue)
	{
	}
}
