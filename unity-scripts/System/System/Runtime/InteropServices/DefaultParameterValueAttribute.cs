namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class DefaultParameterValueAttribute : Attribute
{
	private object value;

	public object Value => null;

	public DefaultParameterValueAttribute(object value)
	{
	}
}
