namespace Sentry;

[Nullable(0)]
[NullableContext(2)]
public sealed class UserFeedback : ISentryJsonSerializable
{
	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, SentryId> <0>__FromJson; //Field offset: 0x0

	}

	[CompilerGenerated]
	private readonly SentryId <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Email>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Comments>k__BackingField; //Field offset: 0x30

	public string Comments
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Email
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SentryId EventId
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UserFeedback(SentryId eventId, string name, string email, string comments) { }

	[NullableContext(1)]
	public static UserFeedback FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Comments() { }

	[CompilerGenerated]
	public string get_Email() { }

	[CompilerGenerated]
	public SentryId get_EventId() { }

	[CompilerGenerated]
	public string get_Name() { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

