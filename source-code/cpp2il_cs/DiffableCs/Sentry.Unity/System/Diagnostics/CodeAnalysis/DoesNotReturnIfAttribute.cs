namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Parameter (2048), Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class DoesNotReturnIfAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <ParameterValue>k__BackingField; //Field offset: 0x10

	public bool ParameterValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DoesNotReturnIfAttribute(bool parameterValue) { }

	[CompilerGenerated]
	public bool get_ParameterValue() { }

}

