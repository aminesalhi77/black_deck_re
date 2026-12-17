namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Parameter (2048))]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
internal sealed class NotNullWhenAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <ReturnValue>k__BackingField; //Field offset: 0x10

	public NotNullWhenAttribute(bool returnValue) { }

}

