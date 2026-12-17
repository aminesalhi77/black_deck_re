namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ClientReportRecorder : IClientReportRecorder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<DiscardReasonWithCategory, Int32>, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GenerateClientReport>b__7_0(KeyValuePair<DiscardReasonWithCategory, Int32> x) { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	private readonly ThreadsafeCounterDictionary<DiscardReasonWithCategory> _discardedEvents; //Field offset: 0x20

	public ClientReportRecorder(SentryOptions options, ISystemClock clock = null) { }

	[NullableContext(2)]
	public override ClientReport GenerateClientReport() { }

	public override void Load(ClientReport clientReport) { }

	public override void RecordDiscardedEvent(DiscardReason reason, DataCategory category, int quantity = 1) { }

}

