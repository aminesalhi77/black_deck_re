namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public class SentrySession : ISentrySession
{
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
	private int _errorCount; //Field offset: 0x58
	private int _sequenceNumber; //Field offset: 0x5C

	public override string DistinctId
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

	[Nullable(1)]
	public override string Release
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public override DateTimeOffset StartTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public override string UserAgent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal SentrySession(SentryId id, string distinctId, DateTimeOffset startTimestamp, string release, string environment, string ipAddress, string userAgent) { }

	public SentrySession(string distinctId, string release, string environment) { }

	[NullableContext(1)]
	internal SessionUpdate CreateUpdate(bool isInitial, DateTimeOffset timestamp, Nullable<SessionEndStatus> endStatus = null) { }

	[CompilerGenerated]
	public override string get_DistinctId() { }

	[CompilerGenerated]
	public override string get_Environment() { }

	public override int get_ErrorCount() { }

	[CompilerGenerated]
	public override SentryId get_Id() { }

	[CompilerGenerated]
	public override string get_IpAddress() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override string get_Release() { }

	[CompilerGenerated]
	public override DateTimeOffset get_StartTimestamp() { }

	[CompilerGenerated]
	public override string get_UserAgent() { }

	public void ReportError() { }

}

