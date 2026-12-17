namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredQuaternion : IObscuredType
{
	internal struct RawEncryptedQuaternion
	{
		public int x; //Field offset: 0x0
		public int y; //Field offset: 0x4
		public int z; //Field offset: 0x8
		public int w; //Field offset: 0xC

	}

	private static readonly Quaternion Identity; //Field offset: 0x0
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private RawEncryptedQuaternion hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x14
	[SerializeField]
	private Quaternion fakeValue; //Field offset: 0x18
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x28

	private static ObscuredQuaternion() { }

	private ObscuredQuaternion(Quaternion value) { }

	public ObscuredQuaternion(float x, float y, float z, float w) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	private static bool CompareQuaternionsWithTolerance(Quaternion q1, Quaternion q2) { }

	public static Quaternion Decrypt(RawEncryptedQuaternion value, int key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static Quaternion Decrypt(RawEncryptedQuaternion value) { }

	public static RawEncryptedQuaternion Encrypt(Quaternion value, int key) { }

	public static RawEncryptedQuaternion Encrypt(float x, float y, float z, float w, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static RawEncryptedQuaternion Encrypt(Quaternion value) { }

	public static ObscuredQuaternion FromEncrypted(RawEncryptedQuaternion encrypted, int key) { }

	public static int GenerateKey() { }

	public Quaternion GetDecrypted() { }

	public RawEncryptedQuaternion GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public RawEncryptedQuaternion GetEncrypted() { }

	public virtual int GetHashCode() { }

	private Quaternion InternalDecrypt() { }

	public static Quaternion op_Implicit(ObscuredQuaternion value) { }

	public static ObscuredQuaternion op_Implicit(Quaternion value) { }

	public override void RandomizeCryptoKey() { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(RawEncryptedQuaternion encrypted) { }

	public void SetEncrypted(RawEncryptedQuaternion encrypted, int key) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

