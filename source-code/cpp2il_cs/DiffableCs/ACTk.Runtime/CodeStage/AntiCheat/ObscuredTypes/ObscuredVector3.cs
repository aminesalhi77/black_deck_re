namespace CodeStage.AntiCheat.ObscuredTypes;

[DefaultMember("Item")]
public struct ObscuredVector3 : IObscuredType
{
	internal struct RawEncryptedVector3
	{
		public int x; //Field offset: 0x0
		public int y; //Field offset: 0x4
		public int z; //Field offset: 0x8

	}

	private static readonly Vector3 Zero; //Field offset: 0x0
	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private RawEncryptedVector3 hiddenValue; //Field offset: 0x4
	[SerializeField]
	private bool inited; //Field offset: 0x10
	[SerializeField]
	private Vector3 fakeValue; //Field offset: 0x14
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x20

	public float Item
	{
		 get { } //Length: 260
		 set { } //Length: 292
	}

	public float x
	{
		 get { } //Length: 304
		 set { } //Length: 184
	}

	public float y
	{
		 get { } //Length: 308
		 set { } //Length: 180
	}

	public float z
	{
		 get { } //Length: 308
		 set { } //Length: 180
	}

	private static ObscuredVector3() { }

	private ObscuredVector3(Vector3 value) { }

	public ObscuredVector3(float x, float y, float z) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	private static bool CompareVectorsWithTolerance(Vector3 vector1, Vector3 vector2) { }

	public static Vector3 Decrypt(RawEncryptedVector3 value, int key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static Vector3 Decrypt(RawEncryptedVector3 value) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static RawEncryptedVector3 Encrypt(Vector3 value) { }

	public static RawEncryptedVector3 Encrypt(Vector3 value, int key) { }

	public static RawEncryptedVector3 Encrypt(float x, float y, float z, int key) { }

	[NullableContext(1)]
	public virtual bool Equals(object other) { }

	public static ObscuredVector3 FromEncrypted(RawEncryptedVector3 encrypted, int key) { }

	public static int GenerateKey() { }

	public float get_Item(int index) { }

	public float get_x() { }

	public float get_y() { }

	public float get_z() { }

	public Vector3 GetDecrypted() { }

	public RawEncryptedVector3 GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public RawEncryptedVector3 GetEncrypted() { }

	public virtual int GetHashCode() { }

	private Vector3 InternalDecrypt() { }

	public static ObscuredVector3 op_Addition(ObscuredVector3 a, ObscuredVector3 b) { }

	public static ObscuredVector3 op_Addition(ObscuredVector3 a, Vector3 b) { }

	public static ObscuredVector3 op_Addition(Vector3 a, ObscuredVector3 b) { }

	public static ObscuredVector3 op_Division(ObscuredVector3 a, float d) { }

	public static bool op_Equality(ObscuredVector3 lhs, Vector3 rhs) { }

	public static bool op_Equality(Vector3 lhs, ObscuredVector3 rhs) { }

	public static bool op_Equality(ObscuredVector3 lhs, ObscuredVector3 rhs) { }

	public static ObscuredVector3 op_Implicit(Vector3 value) { }

	public static Vector3 op_Implicit(ObscuredVector3 value) { }

	public static bool op_Inequality(ObscuredVector3 lhs, Vector3 rhs) { }

	public static bool op_Inequality(Vector3 lhs, ObscuredVector3 rhs) { }

	public static bool op_Inequality(ObscuredVector3 lhs, ObscuredVector3 rhs) { }

	public static ObscuredVector3 op_Multiply(ObscuredVector3 a, float d) { }

	public static ObscuredVector3 op_Multiply(float d, ObscuredVector3 a) { }

	public static ObscuredVector3 op_Subtraction(ObscuredVector3 a, Vector3 b) { }

	public static ObscuredVector3 op_Subtraction(Vector3 a, ObscuredVector3 b) { }

	public static ObscuredVector3 op_Subtraction(ObscuredVector3 a, ObscuredVector3 b) { }

	public static ObscuredVector3 op_UnaryNegation(ObscuredVector3 a) { }

	public override void RandomizeCryptoKey() { }

	public void set_Item(int index, float value) { }

	public void set_x(float value) { }

	public void set_y(float value) { }

	public void set_z(float value) { }

	public void SetEncrypted(RawEncryptedVector3 encrypted, int key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(RawEncryptedVector3 encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public string ToString(string format) { }

}

