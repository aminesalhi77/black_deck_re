namespace Sentry.Internal;

[IsReadOnly]
internal struct DataCategory : IEquatable<DataCategory>, IComparable<DataCategory>, IEnumeration, IComparable
{
	public static DataCategory Attachment; //Field offset: 0x0
	public static DataCategory Default; //Field offset: 0x8
	public static DataCategory Error; //Field offset: 0x10
	public static DataCategory Internal; //Field offset: 0x18
	public static DataCategory Security; //Field offset: 0x20
	public static DataCategory Session; //Field offset: 0x28
	public static DataCategory Span; //Field offset: 0x30
	public static DataCategory Transaction; //Field offset: 0x38
	public static DataCategory Profile; //Field offset: 0x40
	[Nullable(1)]
	private readonly string _value; //Field offset: 0x0

	[Nullable(1)]
	private override string Sentry.Internal.IEnumeration.Value
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	private static DataCategory() { }

	[NullableContext(1)]
	public DataCategory(string value) { }

	public override int CompareTo(DataCategory other) { }

	[NullableContext(2)]
	public override int CompareTo(object obj) { }

	public override bool Equals(DataCategory other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	[NullableContext(1)]
	private override string Sentry.Internal.IEnumeration.get_Value() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

