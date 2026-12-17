namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class DuplicateEventDetectionEventProcessor : ISentryEventProcessor
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public DuplicateEventDetectionEventProcessor <>4__this; //Field offset: 0x10
		public SentryId eventId; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <IsDuplicate>b__0(Exception e) { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly ConditionalWeakTable<Object, Object> _capturedObjects; //Field offset: 0x18

	public DuplicateEventDetectionEventProcessor(SentryOptions options) { }

	private bool IsDuplicate(Exception ex, SentryId eventId, bool debugLog) { }

	public override SentryEvent Process(SentryEvent event) { }

}

