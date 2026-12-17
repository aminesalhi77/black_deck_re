namespace Sentry;

[DebuggerDisplay("Message: {Message}, Type: {Type}")]
[Nullable(0)]
[NullableContext(2)]
public sealed class Breadcrumb : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_Data>b__14_0(KeyValuePair<String, String> x) { }

		[NullableContext(0)]
		internal string <get_Data>b__14_1(KeyValuePair<String, String> x) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IReadOnlyDictionary<String, String> _data; //Field offset: 0x10
	private readonly string _message; //Field offset: 0x18
	private bool _sendDefaultPii; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Type>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Category>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BreadcrumbLevel <Level>k__BackingField; //Field offset: 0x48

	public string Category
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public private IReadOnlyDictionary<String, String> Data
	{
		 get { } //Length: 412
		private set { } //Length: 8
	}

	public BreadcrumbLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private string Message
	{
		 get { } //Length: 120
		private set { } //Length: 8
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal Breadcrumb(Nullable<DateTimeOffset> timestamp = null, string message = null, string type = null, IReadOnlyDictionary<String, String> data = null, string category = null, BreadcrumbLevel level = 0) { }

	[NullableContext(1)]
	public static Breadcrumb FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Category() { }

	public IReadOnlyDictionary<String, String> get_Data() { }

	[CompilerGenerated]
	public BreadcrumbLevel get_Level() { }

	public string get_Message() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public string get_Type() { }

	internal void Redact() { }

	private void set_Data(IReadOnlyDictionary<String, String> value) { }

	private void set_Message(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

