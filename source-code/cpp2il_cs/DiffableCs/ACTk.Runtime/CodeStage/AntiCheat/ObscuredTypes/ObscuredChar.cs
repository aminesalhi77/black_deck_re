namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredChar : IObscuredType, IEquatable<ObscuredChar>, IComparable<ObscuredChar>, IComparable<Char>, IComparable
{
	private char currentCryptoKey; //Field offset: 0x0
	private char hiddenValue; //Field offset: 0x2
	private bool inited; //Field offset: 0x4
	private char fakeValue; //Field offset: 0x6
	private bool fakeValueActive; //Field offset: 0x8

	private ObscuredChar(char value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredChar other) { }

	public override int CompareTo(char other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public static char Decrypt(char value, char key) { }

	public static char Encrypt(char value, char key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static char EncryptDecrypt(char value) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static char EncryptDecrypt(char value, char key) { }

	public override bool Equals(ObscuredChar obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredChar FromEncrypted(char encrypted) { }

	public static ObscuredChar FromEncrypted(char encrypted, char key) { }

	public static char GenerateKey() { }

	public char GetDecrypted() { }

	public char GetEncrypted(out char key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public char GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredChar Increment(ObscuredChar input, int increment) { }

	private char InternalDecrypt() { }

	public static ObscuredChar op_Decrement(ObscuredChar input) { }

	public static char op_Implicit(ObscuredChar value) { }

	public static ObscuredChar op_Implicit(char value) { }

	public static ObscuredChar op_Increment(ObscuredChar input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(char encrypted, char key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(char encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(char newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

}

