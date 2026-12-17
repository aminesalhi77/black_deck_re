namespace CodeStage.AntiCheat.ObscuredTypes;

[Nullable(0)]
[NullableContext(1)]
public struct ObscuredByte : IObscuredType, IFormattable, IEquatable<ObscuredByte>, IComparable<ObscuredByte>, IComparable<Byte>, IComparable
{
	private byte currentCryptoKey; //Field offset: 0x0
	private byte hiddenValue; //Field offset: 0x1
	private bool inited; //Field offset: 0x2
	private byte fakeValue; //Field offset: 0x3
	private bool fakeValueActive; //Field offset: 0x4

	private ObscuredByte(byte value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredByte other) { }

	public override int CompareTo(byte other) { }

	public override int CompareTo(object obj) { }

	public static byte Decrypt(byte value, byte key) { }

	public static void Decrypt(Byte[] value, byte key) { }

	public static byte Encrypt(byte value, byte key) { }

	public static void Encrypt(Byte[] value, byte key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static byte EncryptDecrypt(byte value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static byte EncryptDecrypt(Byte[] value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static void EncryptDecrypt(Byte[] value, byte key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static byte EncryptDecrypt(byte value, byte key) { }

	public override bool Equals(ObscuredByte obj) { }

	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredByte FromEncrypted(byte encrypted) { }

	public static ObscuredByte FromEncrypted(byte encrypted, byte key) { }

	public static byte GenerateKey() { }

	public byte GetDecrypted() { }

	public byte GetEncrypted(out byte key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public byte GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredByte Increment(ObscuredByte input, int increment) { }

	private byte InternalDecrypt() { }

	public static ObscuredByte op_Decrement(ObscuredByte input) { }

	public static byte op_Implicit(ObscuredByte value) { }

	public static ObscuredByte op_Implicit(byte value) { }

	public static ObscuredByte op_Increment(ObscuredByte input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(byte encrypted, byte key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(byte encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(byte newKey) { }

	public string ToString(IFormatProvider provider) { }

	public string ToString(string format) { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider provider) { }

}

