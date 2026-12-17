namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredDouble : IObscuredType, IFormattable, IEquatable<ObscuredDouble>, IComparable<ObscuredDouble>, IComparable<Double>, IComparable
{
	private struct DoubleLongBytesUnion
	{
		internal double d; //Field offset: 0x0
		internal long l; //Field offset: 0x0
		internal ACTkByte8 b8; //Field offset: 0x0

		private static DoubleLongBytesUnion FromDouble(double value) { }

		private static DoubleLongBytesUnion FromLong(long value) { }

		internal static long Migrate(long value, byte fromVersion, byte toVersion) { }

		private DoubleLongBytesUnion Shuffle(long key) { }

		private DoubleLongBytesUnion UnShuffle(long key) { }

		internal static long XorDoubleToLong(double value, long key) { }

		internal static double XorLongToDouble(long value, long key) { }

	}

	[SerializeField]
	private long currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private long hiddenValue; //Field offset: 0x8
	[FormerlySerializedAs("hiddenValue")]
	[SerializeField]
	private ACTkByte8 hiddenValueOldByte8; //Field offset: 0x10
	[SerializeField]
	private bool inited; //Field offset: 0x18
	[SerializeField]
	private double fakeValue; //Field offset: 0x20
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x28

	private ObscuredDouble(double value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public override int CompareTo(double other) { }

	public override int CompareTo(ObscuredDouble other) { }

	public static double Decrypt(long value, long key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static double Decrypt(long value) { }

	public static long Encrypt(double value, long key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static long Encrypt(double value) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ObscuredDouble obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredDouble FromEncrypted(long encrypted) { }

	public static ObscuredDouble FromEncrypted(long encrypted, long key) { }

	public static long GenerateKey() { }

	public double GetDecrypted() { }

	public long GetEncrypted(out long key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public long GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredDouble Increment(ObscuredDouble input, double increment) { }

	private double InternalDecrypt() { }

	public static long MigrateEncrypted(long encrypted, byte fromVersion = 0, byte toVersion = 2) { }

	public static ObscuredDouble op_Decrement(ObscuredDouble input) { }

	public static ObscuredDouble op_Explicit(ObscuredFloat f) { }

	public static double op_Implicit(ObscuredDouble value) { }

	public static ObscuredDouble op_Implicit(double value) { }

	public static ObscuredDouble op_Increment(ObscuredDouble input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(long encrypted, long key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(long encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(long newKey) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

