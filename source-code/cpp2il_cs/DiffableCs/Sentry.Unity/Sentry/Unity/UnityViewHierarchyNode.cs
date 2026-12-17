namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
internal class UnityViewHierarchyNode : ViewHierarchyNode
{
	[CompilerGenerated]
	private string <Tag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Rotation>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Scale>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <Active>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<String> <Extras>k__BackingField; //Field offset: 0x48

	public Nullable<Boolean> Active
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<String> Extras
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Position
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Scale
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[NullableContext(1)]
	public UnityViewHierarchyNode(string name) { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Active() { }

	[CompilerGenerated]
	public List<String> get_Extras() { }

	[CompilerGenerated]
	public string get_Position() { }

	[CompilerGenerated]
	public string get_Rotation() { }

	[CompilerGenerated]
	public string get_Scale() { }

	[CompilerGenerated]
	public string get_Tag() { }

	[CompilerGenerated]
	public void set_Active(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public void set_Extras(List<String> value) { }

	[CompilerGenerated]
	public void set_Position(string value) { }

	[CompilerGenerated]
	public void set_Rotation(string value) { }

	[CompilerGenerated]
	public void set_Scale(string value) { }

	[CompilerGenerated]
	public void set_Tag(string value) { }

	[NullableContext(1)]
	protected virtual void WriteAdditionalProperties(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

