namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredUShort : IObscuredType, IFormattable, IEquatable<ObscuredUShort>, IComparable<ObscuredUShort>, IComparable<UInt16>, IComparable
{
	private ushort currentCryptoKey; //Field offset: 0x0
	private ushort hiddenValue; //Field offset: 0x2
	private bool inited; //Field offset: 0x4
	private ushort fakeValue; //Field offset: 0x6
	private bool fakeValueActive; //Field offset: 0x8

	private ObscuredUShort(ushort value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredUShort other) { }

	public override int CompareTo(ushort other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public static ushort Decrypt(ushort value, ushort key) { }

	public static ushort Encrypt(ushort value, ushort key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static ushort EncryptDecrypt(ushort value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static ushort EncryptDecrypt(ushort value, ushort key) { }

	public override bool Equals(ObscuredUShort obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredUShort FromEncrypted(ushort encrypted) { }

	public static ObscuredUShort FromEncrypted(ushort encrypted, ushort key) { }

	public static ushort GenerateKey() { }

	public ushort GetDecrypted() { }

	public ushort GetEncrypted(out ushort key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public ushort GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredUShort Increment(ObscuredUShort input, int increment) { }

	private ushort InternalDecrypt() { }

	public static ObscuredUShort op_Decrement(ObscuredUShort input) { }

	public static ushort op_Implicit(ObscuredUShort value) { }

	public static ObscuredUShort op_Implicit(ushort value) { }

	public static ObscuredUShort op_Increment(ObscuredUShort input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(ushort encrypted, ushort key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(ushort encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(ushort newKey) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

