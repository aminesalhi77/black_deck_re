namespace CodeStage.AntiCheat.ObscuredTypes;

[DefaultMember("Item")]
public struct ObscuredVector2Int : IObscuredType
{
	internal struct RawEncryptedVector2Int
	{
		public int x; //Field offset: 0x0
		public int y; //Field offset: 0x4

	}

	private static readonly Vector2Int Zero; //Field offset: 0x0
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private RawEncryptedVector2Int hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0xC
	[SerializeField]
	private Vector2Int fakeValue; //Field offset: 0x10
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x18

	public int Item
	{
		 get { } //Length: 212
		 set { } //Length: 300
	}

	public int x
	{
		 get { } //Length: 212
		 set { } //Length: 84
	}

	public int y
	{
		 get { } //Length: 216
		 set { } //Length: 80
	}

	private static ObscuredVector2Int() { }

	private ObscuredVector2Int(Vector2Int value) { }

	public ObscuredVector2Int(int x, int y) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static Vector2Int Decrypt(RawEncryptedVector2Int value) { }

	public static Vector2Int Decrypt(RawEncryptedVector2Int value, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static RawEncryptedVector2Int Encrypt(Vector2Int value) { }

	public static RawEncryptedVector2Int Encrypt(Vector2Int value, int key) { }

	public static RawEncryptedVector2Int Encrypt(int x, int y, int key) { }

	public static ObscuredVector2Int FromEncrypted(RawEncryptedVector2Int encrypted, int key) { }

	public static int GenerateKey() { }

	public int get_Item(int index) { }

	public int get_x() { }

	public int get_y() { }

	public Vector2Int GetDecrypted() { }

	public RawEncryptedVector2Int GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public RawEncryptedVector2Int GetEncrypted() { }

	public virtual int GetHashCode() { }

	private Vector2Int InternalDecrypt() { }

	public static ObscuredVector2Int op_Implicit(Vector2Int value) { }

	public static Vector2Int op_Implicit(ObscuredVector2Int value) { }

	public static Vector2 op_Implicit(ObscuredVector2Int value) { }

	public override void RandomizeCryptoKey() { }

	public void set_Item(int index, int value) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(RawEncryptedVector2Int encrypted) { }

	public void SetEncrypted(RawEncryptedVector2Int encrypted, int key) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

