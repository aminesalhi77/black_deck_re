namespace System.Numerics;

[IsReadOnly]
public struct BigInteger : IFormattable, IComparable, IComparable<BigInteger>, IEquatable<BigInteger>
{
	private enum GetBytesMode
	{
		AllocateArray = 0,
		Count = 1,
		Span = 2,
	}

	private const int knMaskHighBit = -2147483648; //Field offset: 0x0
	private const uint kuMaskHighBit = 2147483648; //Field offset: 0x0
	private const int kcbitUint = 32; //Field offset: 0x0
	private const int kcbitUlong = 64; //Field offset: 0x0
	private const int DecimalScaleFactorMask = 16711680; //Field offset: 0x0
	private const int DecimalSignMask = -2147483648; //Field offset: 0x0
	private static readonly BigInteger s_bnMinInt; //Field offset: 0x0
	private static readonly BigInteger s_bnOneInt; //Field offset: 0x10
	private static readonly BigInteger s_bnZeroInt; //Field offset: 0x20
	private static readonly BigInteger s_bnMinusOneInt; //Field offset: 0x30
	private static readonly Byte[] s_success; //Field offset: 0x40
	internal readonly int _sign; //Field offset: 0x0
	internal readonly UInt32[] _bits; //Field offset: 0x8

	public bool IsOne
	{
		 get { } //Length: 36
	}

	public bool IsZero
	{
		 get { } //Length: 16
	}

	public static BigInteger MinusOne
	{
		 get { } //Length: 88
	}

	public static BigInteger One
	{
		 get { } //Length: 88
	}

	public static BigInteger Zero
	{
		 get { } //Length: 88
	}

	private static BigInteger() { }

	internal BigInteger(UInt32[] value, bool negative) { }

	internal BigInteger(int n, UInt32[] rgu) { }

	public BigInteger(ReadOnlySpan<Byte> value, bool isUnsigned = false, bool isBigEndian = false) { }

	[CLSCompliant(False)]
	public BigInteger(Byte[] value) { }

	public BigInteger(decimal value) { }

	public BigInteger(int value) { }

	public BigInteger(float value) { }

	[CLSCompliant(False)]
	public BigInteger(ulong value) { }

	public BigInteger(long value) { }

	[CLSCompliant(False)]
	public BigInteger(uint value) { }

	public BigInteger(double value) { }

	public static BigInteger Abs(BigInteger value) { }

	private static BigInteger Add(UInt32[] leftBits, int leftSign, UInt32[] rightBits, int rightSign) { }

	public override int CompareTo(object obj) { }

	public int CompareTo(long other) { }

	public override int CompareTo(BigInteger other) { }

	public virtual bool Equals(object obj) { }

	public bool Equals(long other) { }

	public override bool Equals(BigInteger other) { }

	public bool get_IsOne() { }

	public bool get_IsZero() { }

	public static BigInteger get_MinusOne() { }

	public static BigInteger get_One() { }

	public static BigInteger get_Zero() { }

	internal static int GetDiffLength(UInt32[] rgu1, UInt32[] rgu2, int cu) { }

	public virtual int GetHashCode() { }

	private static bool GetPartsForBitManipulation(ref BigInteger x, out UInt32[] xd, out int xl) { }

	public static double Log(BigInteger value, double baseValue) { }

	public static double Log10(BigInteger value) { }

	public static BigInteger op_Addition(BigInteger left, BigInteger right) { }

	public static BigInteger op_Division(BigInteger dividend, BigInteger divisor) { }

	public static bool op_Equality(BigInteger left, long right) { }

	public static bool op_Equality(BigInteger left, BigInteger right) { }

	public static int op_Explicit(BigInteger value) { }

	public static long op_Explicit(BigInteger value) { }

	public static byte op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static uint op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static ushort op_Explicit(BigInteger value) { }

	public static short op_Explicit(BigInteger value) { }

	public static float op_Explicit(BigInteger value) { }

	public static double op_Explicit(BigInteger value) { }

	public static decimal op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static sbyte op_Explicit(BigInteger value) { }

	[CLSCompliant(False)]
	public static ulong op_Explicit(BigInteger value) { }

	public static bool op_GreaterThan(BigInteger left, long right) { }

	public static bool op_GreaterThan(BigInteger left, BigInteger right) { }

	public static bool op_GreaterThanOrEqual(BigInteger left, BigInteger right) { }

	public static bool op_GreaterThanOrEqual(BigInteger left, long right) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(uint value) { }

	public static BigInteger op_Implicit(long value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(ulong value) { }

	public static BigInteger op_Implicit(byte value) { }

	public static BigInteger op_Implicit(short value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(ushort value) { }

	[CLSCompliant(False)]
	public static BigInteger op_Implicit(sbyte value) { }

	public static BigInteger op_Implicit(int value) { }

	public static bool op_Inequality(BigInteger left, long right) { }

	public static bool op_Inequality(BigInteger left, BigInteger right) { }

	public static BigInteger op_LeftShift(BigInteger value, int shift) { }

	public static bool op_LessThan(long left, BigInteger right) { }

	public static bool op_LessThan(BigInteger left, long right) { }

	public static bool op_LessThan(BigInteger left, BigInteger right) { }

	public static bool op_LessThanOrEqual(long left, BigInteger right) { }

	public static bool op_LessThanOrEqual(BigInteger left, long right) { }

	public static bool op_LessThanOrEqual(BigInteger left, BigInteger right) { }

	public static BigInteger op_Modulus(BigInteger dividend, BigInteger divisor) { }

	public static BigInteger op_Multiply(BigInteger left, BigInteger right) { }

	public static BigInteger op_RightShift(BigInteger value, int shift) { }

	public static BigInteger op_Subtraction(BigInteger left, BigInteger right) { }

	public static BigInteger op_UnaryNegation(BigInteger value) { }

	public static BigInteger Parse(string value, NumberStyles style, IFormatProvider provider) { }

	public static BigInteger Parse(string value, IFormatProvider provider) { }

	public static BigInteger Pow(BigInteger value, int exponent) { }

	private static BigInteger Subtract(UInt32[] leftBits, int leftSign, UInt32[] rightBits, int rightSign) { }

	public virtual string ToString() { }

	public string ToString(IFormatProvider provider) { }

	public override string ToString(string format, IFormatProvider provider) { }

	private Byte[] TryGetBytes(GetBytesMode mode, Span<Byte> destination, bool isUnsigned, bool isBigEndian, ref int bytesWritten) { }

	public bool TryWriteBytes(Span<Byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false) { }

	internal bool TryWriteOrCountBytes(Span<Byte> destination, out int bytesWritten, bool isUnsigned = false, bool isBigEndian = false) { }

}

