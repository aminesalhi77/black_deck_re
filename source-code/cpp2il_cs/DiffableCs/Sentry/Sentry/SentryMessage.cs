namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryMessage : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, Object> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Object, Boolean> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal object <FromJson>b__14_0(JsonElement j) { }

		[NullableContext(0)]
		internal bool <FromJson>b__14_1(object o) { }

	}

	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private IEnumerable<Object> <Params>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Formatted>k__BackingField; //Field offset: 0x20

	public string Formatted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IEnumerable<Object> Params
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryMessage() { }

	[NullableContext(1)]
	public static SentryMessage FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Formatted() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public IEnumerable<Object> get_Params() { }

	[NullableContext(1)]
	public static SentryMessage op_Implicit(string message) { }

	[CompilerGenerated]
	public void set_Formatted(string value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Params(IEnumerable<Object> value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

