namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredLong : IObscuredType, IFormattable, IEquatable<ObscuredLong>, IComparable<ObscuredLong>, IComparable<Int64>, IComparable
{
	[SerializeField]
	private long currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private long hiddenValue; //Field offset: 0x8
	[SerializeField]
	private bool inited; //Field offset: 0x10
	[SerializeField]
	private long fakeValue; //Field offset: 0x18
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x20

	private ObscuredLong(long value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredLong other) { }

	public override int CompareTo(long other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static long Decrypt(long value) { }

	public static long Decrypt(long value, long key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static long Encrypt(long value) { }

	public static long Encrypt(long value, long key) { }

	public override bool Equals(ObscuredLong obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredLong FromEncrypted(long encrypted) { }

	public static ObscuredLong FromEncrypted(long encrypted, long key) { }

	public static long GenerateKey() { }

	public long GetDecrypted() { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public long GetEncrypted() { }

	public long GetEncrypted(out long key) { }

	public virtual int GetHashCode() { }

	private static ObscuredLong Increment(ObscuredLong input, int increment) { }

	private long InternalDecrypt() { }

	public static ObscuredLong op_Decrement(ObscuredLong input) { }

	public static long op_Implicit(ObscuredLong value) { }

	public static ObscuredLong op_Implicit(long value) { }

	public static ObscuredLong op_Increment(ObscuredLong input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(long encrypted, long key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(long encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(long newKey) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

