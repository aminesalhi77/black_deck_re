namespace System.Numerics;

internal static class BigIntegerCalculator
{
	public struct BitsBuffer
	{
		private UInt32[] _bits; //Field offset: 0x0
		private int _length; //Field offset: 0x8

		public BitsBuffer(int size, uint value) { }

		public BitsBuffer(int size, UInt32[] value) { }

		private void Apply(ref BitsBuffer temp, int maxLength) { }

		public UInt32[] GetBits() { }

		public int GetSize() { }

		public void MultiplySelf(ref BitsBuffer value, ref BitsBuffer temp) { }

		public void SquareSelf(ref BitsBuffer temp) { }

	}

	private static int ReducerThreshold; //Field offset: 0x0
	private static int SquareThreshold; //Field offset: 0x4
	private static int AllocationThreshold; //Field offset: 0x8
	private static int MultiplyThreshold; //Field offset: 0xC

	private static BigIntegerCalculator() { }

	private static int ActualLength(UInt32[] value, int length) { }

	private static int ActualLength(UInt32[] value) { }

	public static UInt32[] Add(UInt32[] left, uint right) { }

	public static UInt32[] Add(UInt32[] left, UInt32[] right) { }

	private static void Add(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	private static uint AddDivisor(UInt32* left, int leftLength, UInt32* right, int rightLength) { }

	private static void AddSelf(UInt32* left, int leftLength, UInt32* right, int rightLength) { }

	public static int Compare(UInt32[] left, UInt32[] right) { }

	private static UInt32[] CreateCopy(UInt32[] value) { }

	public static UInt32[] Divide(UInt32[] left, uint right) { }

	public static UInt32[] Divide(UInt32[] left, UInt32[] right) { }

	private static void Divide(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	private static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo) { }

	private static int LeadingZeros(uint value) { }

	private static void Multiply(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	public static UInt32[] Multiply(UInt32[] left, UInt32[] right) { }

	public static UInt32[] Multiply(UInt32[] left, uint right) { }

	public static UInt32[] Pow(uint value, uint power) { }

	public static UInt32[] Pow(UInt32[] value, uint power) { }

	private static int PowBound(uint power, int valueLength, int resultLength) { }

	private static UInt32[] PowCore(uint power, ref BitsBuffer value) { }

	private static void PowCore(uint power, ref BitsBuffer value, ref BitsBuffer result, ref BitsBuffer temp) { }

	public static UInt32[] Remainder(UInt32[] left, UInt32[] right) { }

	public static uint Remainder(UInt32[] left, uint right) { }

	public static UInt32[] Square(UInt32[] value) { }

	private static void Square(UInt32* value, int valueLength, UInt32* bits, int bitsLength) { }

	private static void Subtract(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* bits, int bitsLength) { }

	public static UInt32[] Subtract(UInt32[] left, uint right) { }

	public static UInt32[] Subtract(UInt32[] left, UInt32[] right) { }

	private static void SubtractCore(UInt32* left, int leftLength, UInt32* right, int rightLength, UInt32* core, int coreLength) { }

	private static uint SubtractDivisor(UInt32* left, int leftLength, UInt32* right, int rightLength, ulong q) { }

}

