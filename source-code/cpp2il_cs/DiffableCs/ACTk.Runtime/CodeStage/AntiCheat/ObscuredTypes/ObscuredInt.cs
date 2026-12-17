namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredInt : IObscuredType, IFormattable, IEquatable<ObscuredInt>, IComparable<ObscuredInt>, IComparable<Int32>, IComparable
{
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private int hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x8
	[SerializeField]
	private int fakeValue; //Field offset: 0xC
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x10

	private ObscuredInt(int value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredInt other) { }

	public override int CompareTo(int other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static int Decrypt(int value) { }

	public static int Decrypt(int value, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static int Encrypt(int value) { }

	public static int Encrypt(int value, int key) { }

	public override bool Equals(ObscuredInt obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredInt FromEncrypted(int encrypted) { }

	public static ObscuredInt FromEncrypted(int encrypted, int key) { }

	public static int GenerateKey() { }

	public int GetDecrypted() { }

	public int GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public int GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredInt Increment(ObscuredInt input, int increment) { }

	private int InternalDecrypt() { }

	public static ObscuredInt op_Decrement(ObscuredInt input) { }

	public static ObscuredUInt op_Explicit(ObscuredInt value) { }

	public static ObscuredDouble op_Implicit(ObscuredInt value) { }

	public static ObscuredFloat op_Implicit(ObscuredInt value) { }

	public static int op_Implicit(ObscuredInt value) { }

	public static ObscuredInt op_Implicit(int value) { }

	public static ObscuredInt op_Increment(ObscuredInt input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(int encrypted, int key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(int encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

}

