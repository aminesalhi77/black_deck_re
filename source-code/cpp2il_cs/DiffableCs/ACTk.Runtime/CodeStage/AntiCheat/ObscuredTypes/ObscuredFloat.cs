namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredFloat : IObscuredType, IFormattable, IEquatable<ObscuredFloat>, IComparable<ObscuredFloat>, IComparable<Single>, IComparable
{
	public struct FloatIntBytesUnion
	{
		internal float f; //Field offset: 0x0
		internal int i; //Field offset: 0x0
		internal ACTkByte4 b4; //Field offset: 0x0

		private static FloatIntBytesUnion FromFloat(float value) { }

		private static FloatIntBytesUnion FromInt(int value) { }

		public static int Migrate(int value, byte fromVersion, byte toVersion) { }

		private FloatIntBytesUnion Shuffle(int key) { }

		private FloatIntBytesUnion UnShuffle(int key) { }

		internal static int XorFloatToInt(float value, int key) { }

		internal static float XorIntToFloat(int value, int key) { }

	}

	[SerializeField]
	private int currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private int hiddenValue; //Field offset: 0x4
	[FormerlySerializedAs("hiddenValue")]
	[SerializeField]
	private ACTkByte4 hiddenValueOldByte4; //Field offset: 0x8
	[SerializeField]
	private bool inited; //Field offset: 0xC
	[SerializeField]
	private float fakeValue; //Field offset: 0x10
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x14

	private ObscuredFloat(float value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	public override int CompareTo(float other) { }

	public override int CompareTo(ObscuredFloat other) { }

	public static float Decrypt(int value, int key) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static float Decrypt(int value) { }

	public static int Encrypt(float value, int key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static int Encrypt(float value) { }

	public override bool Equals(ObscuredFloat obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredFloat FromEncrypted(int encrypted) { }

	public static ObscuredFloat FromEncrypted(int encrypted, int key) { }

	public static int GenerateKey() { }

	public float GetDecrypted() { }

	public int GetEncrypted(out int key) { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public int GetEncrypted() { }

	public virtual int GetHashCode() { }

	private static ObscuredFloat Increment(ObscuredFloat input, int increment) { }

	private float InternalDecrypt() { }

	public static int MigrateEncrypted(int encrypted, byte fromVersion = 0, byte toVersion = 2) { }

	public static ObscuredFloat op_Decrement(ObscuredFloat input) { }

	public static float op_Implicit(ObscuredFloat value) { }

	public static ObscuredFloat op_Implicit(float value) { }

	public static ObscuredFloat op_Increment(ObscuredFloat input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(int encrypted, int key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(int encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(int newKey) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

