namespace CodeStage.AntiCheat.ObscuredTypes;

[DefaultMember("Item")]
public struct ObscuredVector3Int : IObscuredType
{
	internal struct RawEncryptedVector3Int
	{
		public int x; //Field offset: 0x0
		public int y; //Field offset: 0x4
		public int z; //Field offset: 0x8

	}

	private static readonly Vector3Int Zero; //Field offset: 0x0
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private RawEncryptedVector3Int hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x10
	[SerializeField]
	private Vector3Int fakeValue; //Field offset: 0x14
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x20

	public int Item
	{
		 get { } //Length: 260
		 set { } //Length: 292
	}

	public int x
	{
		 get { } //Length: 212
		 set { } //Length: 88
	}

	public int y
	{
		 get { } //Length: 216
		 set { } //Length: 92
	}

	public int z
	{
		 get { } //Length: 216
		 set { } //Length: 92
	}

	private static ObscuredVector3Int() { }

	private ObscuredVector3Int(Vector3Int value) { }

	public ObscuredVector3Int(int x, int y, int z) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public static Vector3Int Decrypt(RawEncryptedVector3Int value, int key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static Vector3Int Decrypt(RawEncryptedVector3Int value) { }

	public static RawEncryptedVector3Int Encrypt(Vector3Int value, int key) { }

	public static RawEncryptedVector3Int Encrypt(int x, int y, int z, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static RawEncryptedVector3Int Encrypt(Vector3Int value) { }

	[NullableContext(1)]
	public virtual bool Equals(object other) { }

	public static ObscuredVector3Int FromEncrypted(RawEncryptedVector3Int encrypted, int key) { }

	public static int GenerateKey() { }

	public int get_Item(int index) { }

	public int get_x() { }

	public int get_y() { }

	public int get_z() { }

	public Vector3Int GetDecrypted() { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public RawEncryptedVector3Int GetEncrypted() { }

	public RawEncryptedVector3Int GetEncrypted(out int key) { }

	public virtual int GetHashCode() { }

	private Vector3Int InternalDecrypt() { }

	public static ObscuredVector3Int op_Addition(ObscuredVector3Int a, Vector3Int b) { }

	public static ObscuredVector3Int op_Addition(Vector3Int a, ObscuredVector3Int b) { }

	public static ObscuredVector3Int op_Addition(ObscuredVector3Int a, ObscuredVector3Int b) { }

	public static bool op_Equality(ObscuredVector3Int lhs, Vector3Int rhs) { }

	public static bool op_Equality(ObscuredVector3Int lhs, ObscuredVector3Int rhs) { }

	public static bool op_Equality(Vector3Int lhs, ObscuredVector3Int rhs) { }

	public static Vector3Int op_Implicit(ObscuredVector3Int value) { }

	public static ObscuredVector3Int op_Implicit(Vector3Int value) { }

	public static Vector3 op_Implicit(ObscuredVector3Int value) { }

	public static bool op_Inequality(ObscuredVector3Int lhs, Vector3Int rhs) { }

	public static bool op_Inequality(ObscuredVector3Int lhs, ObscuredVector3Int rhs) { }

	public static bool op_Inequality(Vector3Int lhs, ObscuredVector3Int rhs) { }

	public static ObscuredVector3Int op_Multiply(ObscuredVector3Int a, int d) { }

	public static ObscuredVector3Int op_Subtraction(ObscuredVector3Int a, Vector3Int b) { }

	public static ObscuredVector3Int op_Subtraction(Vector3Int a, ObscuredVector3Int b) { }

	public static ObscuredVector3Int op_Subtraction(ObscuredVector3Int a, ObscuredVector3Int b) { }

	public override void RandomizeCryptoKey() { }

	public void set_Item(int index, int value) { }

	public void set_x(int value) { }

	public void set_y(int value) { }

	public void set_z(int value) { }

	public void SetEncrypted(RawEncryptedVector3Int encrypted, int key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(RawEncryptedVector3Int encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

