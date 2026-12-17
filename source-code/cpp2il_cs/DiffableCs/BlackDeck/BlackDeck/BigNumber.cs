namespace BlackDeck;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct BigNumber : IComparable
{
	private static List<String> _units; //Field offset: 0x0
	private static readonly NumberFormatInfo NumberFormat; //Field offset: 0x8
	private readonly BigInteger _value; //Field offset: 0x0

	private static BigNumber() { }

	public BigNumber(int value) { }

	public BigNumber(float value) { }

	public BigNumber(double value) { }

	public BigNumber(BigInteger value) { }

	public static BigNumber Abs(BigNumber value) { }

	public static BigNumber Clamp(BigNumber value, BigNumber min, BigNumber max) { }

	private int CompareTo(BigNumber other) { }

	public override int CompareTo(object obj) { }

	private int CompareTo(BigInteger other) { }

	private bool Equals(BigInteger other) { }

	private bool Equals(BigNumber other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static BigNumber Max(BigNumber left, BigNumber right) { }

	public static BigNumber Min(BigNumber left, BigNumber right) { }

	public static BigNumber op_Addition(BigNumber value1, int value2) { }

	public static BigNumber op_Addition(BigNumber value1, float value2) { }

	public static BigNumber op_Addition(BigNumber value1, double value2) { }

	public static BigNumber op_Addition(BigNumber left, BigNumber right) { }

	public static BigNumber op_Decrement(BigNumber value) { }

	public static BigNumber op_Division(BigNumber left, BigNumber right) { }

	public static BigNumber op_Division(BigNumber left, int right) { }

	public static BigNumber op_Division(BigNumber left, float right) { }

	public static BigNumber op_Division(BigNumber left, double right) { }

	public static bool op_Equality(BigNumber value1, float value2) { }

	public static bool op_Equality(BigNumber value1, double value2) { }

	public static bool op_Equality(BigNumber value1, int value2) { }

	public static bool op_Equality(BigNumber value1, BigNumber value2) { }

	public static double op_Explicit(BigNumber value) { }

	public static bool op_GreaterThan(BigNumber value1, double value2) { }

	public static bool op_GreaterThan(BigNumber value1, float value2) { }

	public static bool op_GreaterThan(BigNumber value1, int value2) { }

	public static bool op_GreaterThan(BigNumber left, BigNumber right) { }

	public static bool op_GreaterThanOrEqual(BigNumber value1, double value2) { }

	public static bool op_GreaterThanOrEqual(BigNumber value1, float value2) { }

	public static bool op_GreaterThanOrEqual(BigNumber left, BigNumber right) { }

	public static bool op_GreaterThanOrEqual(BigNumber value1, int value2) { }

	public static BigNumber op_Implicit(double value) { }

	public static BigNumber op_Implicit(BigInteger value) { }

	public static BigNumber op_Implicit(int value) { }

	public static BigNumber op_Implicit(float value) { }

	public static BigNumber op_Increment(BigNumber value) { }

	public static bool op_Inequality(BigNumber value1, double value2) { }

	public static bool op_Inequality(BigNumber value1, float value2) { }

	public static bool op_Inequality(BigNumber value1, int value2) { }

	public static bool op_Inequality(BigNumber value1, BigNumber value2) { }

	public static bool op_LessThan(BigNumber value1, int value2) { }

	public static bool op_LessThan(BigNumber value1, float value2) { }

	public static bool op_LessThan(BigNumber left, BigNumber right) { }

	public static bool op_LessThan(BigNumber value1, double value2) { }

	public static bool op_LessThanOrEqual(BigNumber value1, int value2) { }

	public static bool op_LessThanOrEqual(BigNumber value1, float value2) { }

	public static bool op_LessThanOrEqual(BigNumber left, BigNumber right) { }

	public static bool op_LessThanOrEqual(BigNumber value1, double value2) { }

	public static BigNumber op_Modulus(BigNumber left, int right) { }

	public static BigNumber op_Multiply(BigNumber left, float right) { }

	public static BigNumber op_Multiply(BigNumber left, int right) { }

	public static BigNumber op_Multiply(BigNumber left, BigNumber right) { }

	public static BigNumber op_Multiply(BigNumber left, double right) { }

	public static BigNumber op_Subtraction(BigNumber value1, double value2) { }

	public static BigNumber op_Subtraction(BigNumber left, BigNumber right) { }

	public static BigNumber op_Subtraction(BigNumber value1, int value2) { }

	public static BigNumber op_Subtraction(BigNumber value1, float value2) { }

	public static BigNumber op_UnaryNegation(BigNumber value) { }

	public static BigNumber op_UnaryPlus(BigNumber value) { }

	public static void Setup(IReadOnlyList<String> units) { }

	public double ToDouble() { }

	public string ToFormatAnalytics() { }

	public string ToFormatNumber() { }

	public string ToFormatNumberShort() { }

	public int ToInt32() { }

	public virtual string ToString() { }

}

