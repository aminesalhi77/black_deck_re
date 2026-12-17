namespace CodeStage.AntiCheat.ObscuredTypes;

public struct ObscuredDecimal : IObscuredType, IFormattable, IEquatable<ObscuredDecimal>, IComparable<ObscuredDecimal>, IComparable<Decimal>, IComparable
{
	private struct DecimalLongBytesUnion
	{
		private decimal d; //Field offset: 0x0
		private long l1; //Field offset: 0x0
		private ACTkByte16 b16; //Field offset: 0x0
		private long l2; //Field offset: 0x8

		internal static decimal ConvertB16ToDecimal(ACTkByte16 value) { }

		internal static ACTkByte16 ConvertDecimalToB16(decimal value) { }

		private static DecimalLongBytesUnion FromB16(ACTkByte16 value) { }

		private static DecimalLongBytesUnion FromDecimal(decimal value) { }

		internal static decimal XorB16ToDecimal(ACTkByte16 value, long key) { }

		internal static ACTkByte16 XorDecimalToB16(decimal value, long key) { }

		internal static decimal XorDecimalToDecimal(decimal value, long key) { }

		private DecimalLongBytesUnion XorLongs(long key) { }

	}

	[SerializeField]
	private long currentCryptoKey; //Field offset: 0x0
	[SerializeField]
	private ACTkByte16 hiddenValue; //Field offset: 0x8
	[SerializeField]
	private bool inited; //Field offset: 0x18
	private decimal fakeValue; //Field offset: 0x20
	[SerializeField]
	private bool fakeValueActive; //Field offset: 0x30

	private ObscuredDecimal(decimal value) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public void ApplyNewCryptoKey() { }

	public override int CompareTo(ObscuredDecimal other) { }

	public override int CompareTo(decimal other) { }

	[NullableContext(1)]
	public override int CompareTo(object obj) { }

	[Obsolete("Please use new Decrypt(value, key) API instead.", True)]
	public static decimal Decrypt(decimal value) { }

	public static decimal Decrypt(decimal value, long key) { }

	[Obsolete("Please use new Encrypt(value, key) API instead.", True)]
	public static decimal Encrypt(decimal value) { }

	public static decimal Encrypt(decimal value, long key) { }

	public override bool Equals(ObscuredDecimal obj) { }

	[NullableContext(1)]
	public virtual bool Equals(object obj) { }

	[Obsolete("Please use new FromEncrypted(encrypted, key) API instead.", True)]
	public static ObscuredDecimal FromEncrypted(decimal encrypted) { }

	public static ObscuredDecimal FromEncrypted(decimal encrypted, long key) { }

	public static long GenerateKey() { }

	public decimal GetDecrypted() { }

	[Obsolete("Please use new GetEncrypted(out key) API instead.", True)]
	public decimal GetEncrypted() { }

	public decimal GetEncrypted(out long key) { }

	public virtual int GetHashCode() { }

	private static ObscuredDecimal Increment(ObscuredDecimal input, decimal increment) { }

	private decimal InternalDecrypt() { }

	private static ACTkByte16 InternalEncrypt(decimal value, long key) { }

	public static ObscuredDecimal op_Decrement(ObscuredDecimal input) { }

	public static ObscuredDecimal op_Explicit(ObscuredFloat f) { }

	public static decimal op_Implicit(ObscuredDecimal value) { }

	public static ObscuredDecimal op_Implicit(decimal value) { }

	public static ObscuredDecimal op_Increment(ObscuredDecimal input) { }

	public override void RandomizeCryptoKey() { }

	public void SetEncrypted(decimal encrypted, long key) { }

	[Obsolete("Please use new SetEncrypted(encrypted, key) API instead.", True)]
	public void SetEncrypted(decimal encrypted) { }

	[Obsolete("This API is redundant and does not perform any actions. It will be removed in future updates.")]
	public static void SetNewCryptoKey(long newKey) { }

	[NullableContext(1)]
	public string ToString(string format) { }

	[NullableContext(1)]
	public string ToString(IFormatProvider provider) { }

	[NullableContext(1)]
	public override string ToString(string format, IFormatProvider provider) { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

