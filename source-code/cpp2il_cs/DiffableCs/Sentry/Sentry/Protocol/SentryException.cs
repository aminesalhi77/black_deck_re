namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryException : ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryStackTrace> <0>__FromJson; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JsonElement, Mechanism> <1>__FromJson; //Field offset: 0x8

	}

	[CompilerGenerated]
	private string <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Module>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <ThreadId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private SentryStackTrace <Stacktrace>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Mechanism <Mechanism>k__BackingField; //Field offset: 0x38

	public Mechanism Mechanism
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Module
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryStackTrace Stacktrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ThreadId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryException() { }

	[NullableContext(1)]
	public static SentryException FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Mechanism get_Mechanism() { }

	[CompilerGenerated]
	public string get_Module() { }

	[CompilerGenerated]
	public SentryStackTrace get_Stacktrace() { }

	[CompilerGenerated]
	public int get_ThreadId() { }

	[CompilerGenerated]
	public string get_Type() { }

	[CompilerGenerated]
	public string get_Value() { }

	[CompilerGenerated]
	public void set_Mechanism(Mechanism value) { }

	[CompilerGenerated]
	public void set_Module(string value) { }

	[CompilerGenerated]
	public void set_Stacktrace(SentryStackTrace value) { }

	[CompilerGenerated]
	public void set_ThreadId(int value) { }

	[CompilerGenerated]
	public void set_Type(string value) { }

	[CompilerGenerated]
	public void set_Value(string value) { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

