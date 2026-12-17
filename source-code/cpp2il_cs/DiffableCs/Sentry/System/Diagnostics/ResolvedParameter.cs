namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class ResolvedParameter
{
	[CompilerGenerated]
	[Nullable(2)]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ResolvedType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private string <Prefix>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsDynamicType>k__BackingField; //Field offset: 0x28

	public bool IsDynamicType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[Nullable(2)]
	public string Name
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Prefix
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public Type ResolvedType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ResolvedParameter(Type resolvedType) { }

	public StringBuilder Append(StringBuilder sb) { }

	protected override void AppendTypeName(StringBuilder sb) { }

	[CompilerGenerated]
	public bool get_IsDynamicType() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Name() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Prefix() { }

	[CompilerGenerated]
	public Type get_ResolvedType() { }

	[CompilerGenerated]
	public void set_IsDynamicType(bool value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Name(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Prefix(string value) { }

	[CompilerGenerated]
	public void set_ResolvedType(Type value) { }

	public virtual string ToString() { }

}

