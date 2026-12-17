namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(192, Inherited = False, AllowMultiple = True)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[Nullable(0)]
[NullableContext(1)]
internal sealed class MemberNotNullWhenAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <ReturnValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly String[] <Members>k__BackingField; //Field offset: 0x18

	public String[] Members
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool ReturnValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MemberNotNullWhenAttribute(bool returnValue, string member) { }

	public MemberNotNullWhenAttribute(bool returnValue, String[] members) { }

	[CompilerGenerated]
	public String[] get_Members() { }

	[CompilerGenerated]
	public bool get_ReturnValue() { }

}

