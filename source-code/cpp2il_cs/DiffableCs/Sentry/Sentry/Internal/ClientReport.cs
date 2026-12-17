namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ClientReport : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<DiscardReasonWithCategory, Int32>, Boolean> <>9__7_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<DiscardReasonWithCategory, Int32>, DiscardReason> <>9__7_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<KeyValuePair`2<DiscardReasonWithCategory, Int32>, DataCategory> <>9__7_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<JsonElement, <>f__AnonymousType0`3<String, String, Int32>> <>9__8_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<<>f__AnonymousType0`3<String, String, Int32>, DiscardReasonWithCategory> <>9__8_1; //Field offset: 0x28
		[Nullable(0)]
		public static Func<<>f__AnonymousType0`3<String, String, Int32>, Int32> <>9__8_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal <>f__AnonymousType0<String, String, Int32> <FromJson>b__8_0(JsonElement x) { }

		[NullableContext(0)]
		internal DiscardReasonWithCategory <FromJson>b__8_1(<>f__AnonymousType0<String, String, Int32> x) { }

		[NullableContext(0)]
		internal int <FromJson>b__8_2(<>f__AnonymousType0<String, String, Int32> x) { }

		[NullableContext(0)]
		internal bool <WriteTo>b__7_0(KeyValuePair<DiscardReasonWithCategory, Int32> x) { }

		[NullableContext(0)]
		internal DiscardReason <WriteTo>b__7_1(KeyValuePair<DiscardReasonWithCategory, Int32> x) { }

		[NullableContext(0)]
		internal DataCategory <WriteTo>b__7_2(KeyValuePair<DiscardReasonWithCategory, Int32> x) { }

	}

	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<DiscardReasonWithCategory, Int32> <DiscardedEvents>k__BackingField; //Field offset: 0x20

	public IReadOnlyDictionary<DiscardReasonWithCategory, Int32> DiscardedEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public ClientReport(DateTimeOffset timestamp, IReadOnlyDictionary<DiscardReasonWithCategory, Int32> discardedEvents) { }

	public static ClientReport FromJson(JsonElement json) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<DiscardReasonWithCategory, Int32> get_DiscardedEvents() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

