namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredULong : IObscuredType, IFormattable, IEquatable<ObscuredULong>, IComparable<ObscuredULong>, IComparable<UInt64>, IComparable
{
	[SerializeField]
	private ulong currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private ulong hiddenValue; //Field offset: 0x8
	[SerializeField]
	private bool inited; //Field offset: 0x10
	[SerializeField]
	private ulong fakeValue; //Field offset: 0x18
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x20

	private ObscuredULong(ulong value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredULong other) { }

	public override int CompareTo(ulong other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static ulong Decrypt(ulong value) { }

	public static ulong Decrypt(ulong value, ulong key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static ulong Encrypt(ulong value) { }

	public static ulong Encrypt(ulong value, ulong key) { }

	public override bool Equals(ObscuredULong obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredULong FromEncrypted(ulong encrypted) { }

	public static ObscuredULong FromEncrypted(ulong encrypted, ulong key) { }

	public static ulong GenerateKey() { }

	public ulong GetDecrypted() { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public ulong GetEncrypted() { }

	public ulong GetEncrypted(out ulong key) { }

	public virtual int GetHashCode() { }

	private static ObscuredULong Increment(ObscuredULong input, int increment) { }

	private ulong InternalDecrypt() { }

	public static ObscuredULong op_Decrement(ObscuredULong input) { }

	public static ulong op_Implicit(ObscuredULong value) { }

	public static ObscuredULong op_Implicit(ulong value) { }

	public static ObscuredULong op_Increment(ObscuredULong input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(ulong encrypted, ulong key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(ulong encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(ulong newKey) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

