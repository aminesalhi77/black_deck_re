namespace Sentry.Internal;

[IsReadOnly]
internal struct DiscardReason : IEquatable<DiscardReason>, IComparable<DiscardReason>, IEnumeration, IComparable
{
	public static DiscardReason BeforeSend; //Field offset: 0x0
	public static DiscardReason BufferOverflow; //Field offset: 0x8
	public static DiscardReason CacheOverflow; //Field offset: 0x10
	public static DiscardReason EventProcessor; //Field offset: 0x18
	public static DiscardReason NetworkError; //Field offset: 0x20
	public static DiscardReason QueueOverflow; //Field offset: 0x28
	public static DiscardReason RateLimitBackoff; //Field offset: 0x30
	public static DiscardReason SampleRate; //Field offset: 0x38
	[Nullable(1)]
	private readonly string _value; //Field offset: 0x0

	[Nullable(1)]
	private override string Sentry.Internal.IEnumeration.Value
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	private static DiscardReason() { }

	[NullableContext(1)]
	public DiscardReason(string value) { }

	public override int CompareTo(DiscardReason other) { }

	[NullableContext(2)]
	public override int CompareTo(object obj) { }

	public override bool Equals(DiscardReason other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	private override string Sentry.Internal.IEnumeration.get_Value() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	public DiscardReasonWithCategory WithCategory(DataCategory category) { }

}

