namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(192, Inherited = False, AllowMultiple = True)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[Nullable(0)]
[NullableContext(1)]
internal sealed class MemberNotNullAttribute : Attribute
{
	[CompilerGenerated]
	private readonly String[] <Members>k__BackingField; //Field offset: 0x10

	public String[] Members
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MemberNotNullAttribute(string member) { }

	public MemberNotNullAttribute(String[] members) { }

	[CompilerGenerated]
	public String[] get_Members() { }

}

