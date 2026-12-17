namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredSByte : IObscuredType, IFormattable, IEquatable<ObscuredSByte>, IComparable<ObscuredSByte>, IComparable<SByte>, IComparable
{
	private sbyte currentCryptoKey; //Field offset: 0x0
	private sbyte hiddenValue; //Field offset: 0x1
	private bool inited; //Field offset: 0x2
	private sbyte fakeValue; //Field offset: 0x3
	private bool fakeValueActive; //Field offset: 0x4

	private ObscuredSByte(sbyte value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredSByte other) { }

	public override int CompareTo(sbyte other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public static sbyte Decrypt(sbyte value, sbyte key) { }

	public static sbyte Encrypt(sbyte value, sbyte key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static sbyte EncryptDecrypt(sbyte value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static sbyte EncryptDecrypt(sbyte value, sbyte key) { }

	public override bool Equals(ObscuredSByte obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredSByte FromEncrypted(sbyte encrypted) { }

	public static ObscuredSByte FromEncrypted(sbyte encrypted, sbyte key) { }

	public static sbyte GenerateKey() { }

	public sbyte GetDecrypted() { }

	public sbyte GetEncrypted(out sbyte key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public sbyte GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredSByte Increment(ObscuredSByte input, int increment) { }

	private sbyte InternalDecrypt() { }

	public static ObscuredSByte op_Decrement(ObscuredSByte input) { }

	public static sbyte op_Implicit(ObscuredSByte value) { }

	public static ObscuredSByte op_Implicit(sbyte value) { }

	public static ObscuredSByte op_Increment(ObscuredSByte input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(sbyte encrypted, sbyte key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(sbyte encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(sbyte newKey) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

