namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredShort : IObscuredType, IFormattable, IEquatable<ObscuredShort>, IComparable<ObscuredShort>, IComparable<Int16>, IComparable
{
	[SerializeField]
	private short currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private short hiddenValue; //Field offset: 0x2
	[SerializeField]
	private bool inited; //Field offset: 0x4
	[SerializeField]
	private short fakeValue; //Field offset: 0x6
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x8

	private ObscuredShort(short value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredShort other) { }

	public override int CompareTo(short other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public static short Decrypt(short value, short key) { }

	public static short Encrypt(short value, short key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static short EncryptDecrypt(short value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static short EncryptDecrypt(short value, short key) { }

	public override bool Equals(ObscuredShort obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredShort FromEncrypted(short encrypted) { }

	public static ObscuredShort FromEncrypted(short encrypted, short key) { }

	public static short GenerateKey() { }

	public short GetDecrypted() { }

	public short GetEncrypted(out short key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public short GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredShort Increment(ObscuredShort input, int increment) { }

	private short InternalDecrypt() { }

	public static ObscuredShort op_Decrement(ObscuredShort input) { }

	public static short op_Implicit(ObscuredShort value) { }

	public static ObscuredShort op_Implicit(short value) { }

	public static ObscuredShort op_Increment(ObscuredShort input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(short encrypted, short key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(short encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(short newKey) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

