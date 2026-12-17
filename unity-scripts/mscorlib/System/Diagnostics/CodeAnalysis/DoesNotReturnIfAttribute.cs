namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
public sealed class DoesNotReturnIfAttribute : Attribute
{
	private readonly bool ParameterValue;

	public DoesNotReturnIfAttribute(bool parameterValue)
	{
	}
}
