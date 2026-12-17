namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(1)]
public sealed class Mechanism : ISentryJsonSerializable
{
	public static readonly string HandledKey; //Field offset: 0x0
	public static readonly string MechanismKey; //Field offset: 0x8
	public static readonly string DescriptionKey; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, Object> <InternalData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, Object> <InternalMeta>k__BackingField; //Field offset: 0x18
	private string _type; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private string <Description>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(2)]
	private string <Source>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(2)]
	private string <HelpLink>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<Boolean> <Handled>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <Synthetic>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private bool <IsExceptionGroup>k__BackingField; //Field offset: 0x43
	[CompilerGenerated]
	private Nullable<Int32> <ExceptionId>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private Nullable<Int32> <ParentId>k__BackingField; //Field offset: 0x4C

	public IDictionary<String, Object> Data
	{
		 get { } //Length: 132
	}

	[Nullable(2)]
	public string Description
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public Nullable<Int32> ExceptionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<Boolean> Handled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string HelpLink
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, Object> InternalData
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	internal Dictionary<String, Object> InternalMeta
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsExceptionGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public Nullable<Int32> ParentId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string Source
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public bool Synthetic
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string Type
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	private static Mechanism() { }

	public Mechanism() { }

	public static Mechanism FromJson(JsonElement json) { }

	public IDictionary<String, Object> get_Data() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Description() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ExceptionId() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_Handled() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_HelpLink() { }

	[CompilerGenerated]
	internal Dictionary<String, Object> get_InternalData() { }

	[CompilerGenerated]
	internal Dictionary<String, Object> get_InternalMeta() { }

	[CompilerGenerated]
	public bool get_IsExceptionGroup() { }

	[CompilerGenerated]
	public Nullable<Int32> get_ParentId() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Source() { }

	[CompilerGenerated]
	public bool get_Synthetic() { }

	public string get_Type() { }

	internal bool IsDefaultOrEmpty() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_ExceptionId(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Handled(Nullable<Boolean> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_HelpLink(string value) { }

	[CompilerGenerated]
	private void set_InternalData(Dictionary<String, Object> value) { }

	[CompilerGenerated]
	private void set_InternalMeta(Dictionary<String, Object> value) { }

	[CompilerGenerated]
	public void set_IsExceptionGroup(bool value) { }

	[CompilerGenerated]
	public void set_ParentId(Nullable<Int32> value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_Source(string value) { }

	[CompilerGenerated]
	public void set_Synthetic(bool value) { }

	public void set_Type(string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

