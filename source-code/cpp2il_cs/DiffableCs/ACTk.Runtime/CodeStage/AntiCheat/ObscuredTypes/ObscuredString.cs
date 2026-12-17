namespace CodeStage.AntiCheat.ObscuredTypes;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class ObscuredString : IObscuredType, IComparable<ObscuredString>, IComparable<String>, IComparable
{
	[SerializeField]
	private string currentCryptoKey; //Field offset: 0x10
	[SerializeField]
	private Byte[] hiddenValue; //Field offset: 0x18
	[SerializeField]
	private Char[] cryptoKey; //Field offset: 0x20
	[SerializeField]
	private Char[] hiddenChars; //Field offset: 0x28
	[SerializeField]
	private bool inited; //Field offset: 0x30
	[SerializeField]
	private string fakeValue; //Field offset: 0x38
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x40

	public char Item
	{
		 get { } //Length: 128
	}

	public int Length
	{
		 get { } //Length: 28
	}

	private ObscuredString() { }

	private ObscuredString(string value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	private static bool ArraysEquals(Char[] a1, Char[] a2) { }

	private bool CompareCharsToString(Char[] chars, string s) { }

	public override int CompareTo(ObscuredString other) { }

	public override int CompareTo(string other) { }

	public override int CompareTo(object obj) { }

	public static string Decrypt(Char[] value, string key) { }

	public static string Decrypt(Char[] value, Char[] key) { }

	public static Char[] Encrypt(Char[] value, Char[] key) { }

	public static Char[] Encrypt(string value, string key) { }

	public static Char[] Encrypt(string value, Char[] key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) APIs instead. This API will be removed in future updates.")]
	public static string EncryptDecrypt(string value, string key) { }

	[Obsolete("Please use new Encrypt(value, key) or Decrypt(value, key) API instead.", True)]
	public static string EncryptDecrypt(string value) { }

	internal static string EncryptDecryptObsolete(string value, string key) { }

	public bool EndsWith(string value, StringComparison comparisonType = 0) { }

	public bool Equals(ObscuredString value, StringComparison comparisonType) { }

	public bool Equals(ObscuredString value) { }

	public virtual bool Equals(object obj) { }

	[Obsolete("Use this only to decrypt data encrypted with previous ACTk versions. Please use FromEncrypted(char[], char[]) in other cases.")]
	public static ObscuredString FromEncrypted(string encrypted, string key = "4441") { }

	public static ObscuredString FromEncrypted(Char[] encrypted, Char[] key) { }

	[Obsolete("Please use version with ref argument or without arguments instead.")]
	public static Char[] GenerateKey(Char[] arrayToFill) { }

	public static void GenerateKey(ref Char[] arrayToFill) { }

	public static Char[] GenerateKey() { }

	public char get_Item(int index) { }

	public int get_Length() { }

	internal static Byte[] GetBytesObsolete(string str) { }

	public string GetDecrypted() { }

	public Char[] GetDecryptedToChars() { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public string GetEncrypted() { }

	public Char[] GetEncrypted(out Char[] key) { }

	public virtual int GetHashCode() { }

	internal static string GetStringObsolete(Byte[] bytes) { }

	private Char[] InternalDecrypt() { }

	private string InternalDecryptToString() { }

	internal static Char[] InternalEncryptDecrypt(Char[] value, Char[] key) { }

	internal void MigrateFromACTkV1() { }

	public static bool op_Equality(ObscuredString a, ObscuredString b) { }

	public static ObscuredString op_Implicit(string value) { }

	public static string op_Implicit(ObscuredString value) { }

	public static bool op_Inequality(ObscuredString a, ObscuredString b) { }

	public override void RandomizeCryptoKey() { }

	[Obsolete("Use this only to decrypt data encrypted with previous ACTk versions. Please use SetEncrypted(char[], char[]) in other cases.")]
	public void SetEncrypted(string encrypted, string key) { }

	public void SetEncrypted(Char[] encrypted, Char[] key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(string encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(string newKey) { }

	public bool StartsWith(string value, StringComparison comparisonType = 0) { }

	public string Substring(int startIndex, int length) { }

	public string Substring(int startIndex) { }

	public virtual string ToString() { }

}

