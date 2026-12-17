namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(10368, AllowMultiple = True, Inherited = False)]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[Nullable(0)]
[NullableContext(1)]
internal sealed class NotNullIfNotNullAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <ParameterName>k__BackingField; //Field offset: 0x10

	public string ParameterName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NotNullIfNotNullAttribute(string parameterName) { }

	[CompilerGenerated]
	public string get_ParameterName() { }

}

