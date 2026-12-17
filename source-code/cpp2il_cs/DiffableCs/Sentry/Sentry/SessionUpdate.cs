namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SessionUpdate : ISentrySession, ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<String, SentryId> <0>__Parse; //Field offset: 0x0

	}

	[CompilerGenerated]
	private readonly SentryId <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DistinctId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <StartTimestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private readonly string <Release>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Environment>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <IpAddress>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <UserAgent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <ErrorCount>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <IsInitial>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly int <SequenceNumber>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly Nullable<SessionEndStatus> <EndStatus>k__BackingField; //Field offset: 0x74

	public override string DistinctId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan Duration
	{
		 get { } //Length: 116
	}

	public Nullable<SessionEndStatus> EndStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ErrorCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override SentryId Id
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public override string IpAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsInitial
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(1)]
	public override string Release
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public int SequenceNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public override string UserAgent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial) { }

	[NullableContext(1)]
	public SessionUpdate(SessionUpdate sessionUpdate, bool isInitial, Nullable<SessionEndStatus> endStatus) { }

	[NullableContext(1)]
	public SessionUpdate(ISentrySession session, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, Nullable<SessionEndStatus> endStatus) { }

	public SessionUpdate(SentryId id, string distinctId, DateTimeOffset startTimestamp, string release, string environment, string ipAddress, string userAgent, int errorCount, bool isInitial, DateTimeOffset timestamp, int sequenceNumber, Nullable<SessionEndStatus> endStatus) { }

	[NullableContext(1)]
	public static SessionUpdate FromJson(JsonElement json) { }

	[CompilerGenerated]
	public override string get_DistinctId() { }

	public TimeSpan get_Duration() { }

	[CompilerGenerated]
	public Nullable<SessionEndStatus> get_EndStatus() { }

	[CompilerGenerated]
	public override string get_Environment() { }

	[CompilerGenerated]
	public override int get_ErrorCount() { }

	[CompilerGenerated]
	public override SentryId get_Id() { }

	[CompilerGenerated]
	public override string get_IpAddress() { }

	[CompilerGenerated]
	public bool get_IsInitial() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_Release() { }

	[CompilerGenerated]
	public int get_SequenceNumber() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public override string get_UserAgent() { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

