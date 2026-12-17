namespace CodeStage.AntiCheat.ObscuredTypes;

[DefaultMember("Item")]
public struct ObscuredVector2 : IObscuredType
{
	internal struct RawEncryptedVector2
	{
		public int x; //Field offset: 0x0
		public int y; //Field offset: 0x4

	}

	private static readonly Vector2 Zero; //Field offset: 0x0
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private RawEncryptedVector2 hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0xC
	[SerializeField]
	private Vector2 fakeValue; //Field offset: 0x10
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x18

	public float Item
	{
		 get { } //Length: 212
		 set { } //Length: 236
	}

	public float x
	{
		 get { } //Length: 304
		 set { } //Length: 148
	}

	public float y
	{
		 get { } //Length: 308
		 set { } //Length: 144
	}

	private static ObscuredVector2() { }

	private ObscuredVector2(Vector2 value) { }

	public ObscuredVector2(float x, float y) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	private static bool CompareVectorsWithTolerance(Vector2 vector1, Vector2 vector2) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static Vector2 Decrypt(RawEncryptedVector2 value) { }

	public static Vector2 Decrypt(RawEncryptedVector2 value, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static RawEncryptedVector2 Encrypt(Vector2 value) { }

	public static RawEncryptedVector2 Encrypt(Vector2 value, int key) { }

	public static RawEncryptedVector2 Encrypt(float x, float y, int key) { }

	public static ObscuredVector2 FromEncrypted(RawEncryptedVector2 encrypted, int key) { }

	public static int GenerateKey() { }

	public float get_Item(int index) { }

	public float get_x() { }

	public float get_y() { }

	public Vector2 GetDecrypted() { }

	public RawEncryptedVector2 GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public RawEncryptedVector2 GetEncrypted() { }

	public virtual int GetHashCode() { }

	private Vector2 InternalDecrypt() { }

	public static ObscuredVector2 op_Implicit(Vector2 value) { }

	public static Vector2 op_Implicit(ObscuredVector2 value) { }

	public static Vector3 op_Implicit(ObscuredVector2 value) { }

	public override void RandomizeCryptoKey() { }

	public void set_Item(int index, float value) { }

	public void set_x(float value) { }

	public void set_y(float value) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(RawEncryptedVector2 encrypted) { }

	public void SetEncrypted(RawEncryptedVector2 encrypted, int key) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

