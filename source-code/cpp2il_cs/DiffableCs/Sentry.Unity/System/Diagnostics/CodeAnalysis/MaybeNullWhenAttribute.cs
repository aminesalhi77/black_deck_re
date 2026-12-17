namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Parameter (2048), Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class MaybeNullWhenAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <ReturnValue>k__BackingField; //Field offset: 0x10

	public bool ReturnValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MaybeNullWhenAttribute(bool returnValue) { }

	[CompilerGenerated]
	public bool get_ReturnValue() { }

}

