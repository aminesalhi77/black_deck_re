namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class PersistedSessionUpdate : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly SessionUpdate <Update>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Nullable<DateTimeOffset> <PauseTimestamp>k__BackingField; //Field offset: 0x18

	public Nullable<DateTimeOffset> PauseTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	public SessionUpdate Update
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PersistedSessionUpdate(SessionUpdate update, Nullable<DateTimeOffset> pauseTimestamp) { }

	public static PersistedSessionUpdate FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<DateTimeOffset> get_PauseTimestamp() { }

	[CompilerGenerated]
	public SessionUpdate get_Update() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

