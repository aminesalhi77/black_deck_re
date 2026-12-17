namespace Sentry.Internal;

[IsReadOnly]
internal struct DiscardReasonWithCategory : IEquatable<DiscardReasonWithCategory>, IComparable<DiscardReasonWithCategory>, IComparable
{
	[CompilerGenerated]
	private readonly DiscardReason <Reason>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly DataCategory <Category>k__BackingField; //Field offset: 0x8

	public DataCategory Category
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DiscardReason Reason
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DiscardReasonWithCategory(string reason, string category) { }

	public DiscardReasonWithCategory(DiscardReason reason, DataCategory category) { }

	public override int CompareTo(DiscardReasonWithCategory other) { }

	[NullableContext(2)]
	public override int CompareTo(object obj) { }

	public override bool Equals(DiscardReasonWithCategory other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public DataCategory get_Category() { }

	[CompilerGenerated]
	public DiscardReason get_Reason() { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

