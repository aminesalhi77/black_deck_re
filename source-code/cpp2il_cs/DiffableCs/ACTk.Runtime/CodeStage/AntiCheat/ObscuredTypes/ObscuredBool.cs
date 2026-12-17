namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredBool : IObscuredType, IEquatable<ObscuredBool>, IComparable<ObscuredBool>, IComparable<Boolean>, IComparable
{
	[SerializeField]
	private byte currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private int hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x8
	[SerializeField]
	private bool fakeValue; //Field offset: 0x9
	[FormerlySerializedAs("fakeValueChanged")]
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0xA

	private ObscuredBool(bool value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(bool other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public override int CompareTo(ObscuredBool other) { }

	public static bool Decrypt(int value, byte key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static bool Decrypt(int value) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static int Encrypt(bool value) { }

	public static int Encrypt(bool value, byte key) { }

	public override bool Equals(ObscuredBool obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredBool FromEncrypted(int encrypted) { }

	public static ObscuredBool FromEncrypted(int encrypted, byte key) { }

	public static byte GenerateKey() { }

	public bool GetDecrypted() { }

	public int GetEncrypted(out byte key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public int GetEncrypted() { }

	public virtual int GetHashCode() { }

	private bool InternalDecrypt() { }

	public static bool op_Implicit(ObscuredBool value) { }

	public static ObscuredBool op_Implicit(bool value) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(int encrypted, byte key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(int encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(byte newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

