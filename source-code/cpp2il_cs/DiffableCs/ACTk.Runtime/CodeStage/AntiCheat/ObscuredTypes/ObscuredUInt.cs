namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredUInt : IObscuredType, IFormattable, IEquatable<ObscuredUInt>, IComparable<ObscuredUInt>, IComparable<UInt32>, IComparable
{
	[SerializeField]
	private uint currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private uint hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x8
	[SerializeField]
	private uint fakeValue; //Field offset: 0xC
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x10

	private ObscuredUInt(uint value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredUInt other) { }

	public override int CompareTo(uint other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static int Decrypt(uint value) { }

	public static uint Decrypt(uint value, uint key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static int Encrypt(uint value) { }

	public static uint Encrypt(uint value, uint key) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ObscuredUInt obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredUInt FromEncrypted(uint encrypted) { }

	public static ObscuredUInt FromEncrypted(uint encrypted, uint key) { }

	public static uint GenerateKey() { }

	public uint GetDecrypted() { }

	public uint GetEncrypted(out uint key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public uint GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredUInt Increment(ObscuredUInt input, int increment) { }

	private uint InternalDecrypt() { }

	public static ObscuredUInt op_Decrement(ObscuredUInt input) { }

	public static ObscuredInt op_Explicit(ObscuredUInt value) { }

	public static uint op_Implicit(ObscuredUInt value) { }

	public static ObscuredUInt op_Implicit(uint value) { }

	public static ObscuredUInt op_Increment(ObscuredUInt input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(uint encrypted, uint key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(uint encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(uint newKey) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

