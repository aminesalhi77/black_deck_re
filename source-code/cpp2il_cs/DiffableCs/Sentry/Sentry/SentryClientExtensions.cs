namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryClientExtensions
{
	[CompilerGenerated]
	[Nullable(2)]
	private static SentryOptions <SentryOptionsForTestingOnly>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	internal static SentryOptions SentryOptionsForTestingOnly
	{
		[CompilerGenerated]
		[NullableContext(2)]
		internal get { } //Length: 72
	}

	[Extension]
	public static SentryId CaptureException(ISentryClient client, Exception ex) { }

	[Extension]
	public static SentryId CaptureMessage(ISentryClient client, string message, SentryLevel level = 1) { }

	[Extension]
	public static void Flush(ISentryClient client, TimeSpan timeout) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static SentryOptions get_SentryOptionsForTestingOnly() { }

	[Extension]
	internal static SentryOptions GetSentryOptions(ISentryClient clientOrHub) { }

}

