namespace Cysharp.Text;

[Nullable(0)]
[NullableContext(1)]
public struct Utf16ValueStringBuilder : IDisposable, IBufferWriter<Char>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TryFormat<SByte> <>9__52_0; //Field offset: 0x8
		[Nullable(0)]
		public static TryFormat<Int16> <>9__52_1; //Field offset: 0x10
		[Nullable(0)]
		public static TryFormat<Int32> <>9__52_2; //Field offset: 0x18
		[Nullable(0)]
		public static TryFormat<Int64> <>9__52_3; //Field offset: 0x20
		[Nullable(0)]
		public static TryFormat<Byte> <>9__52_4; //Field offset: 0x28
		[Nullable(0)]
		public static TryFormat<UInt16> <>9__52_5; //Field offset: 0x30
		[Nullable(0)]
		public static TryFormat<UInt32> <>9__52_6; //Field offset: 0x38
		[Nullable(0)]
		public static TryFormat<UInt64> <>9__52_7; //Field offset: 0x40
		[Nullable(0)]
		public static TryFormat<Single> <>9__52_8; //Field offset: 0x48
		[Nullable(0)]
		public static TryFormat<Double> <>9__52_9; //Field offset: 0x50
		[Nullable(0)]
		public static TryFormat<TimeSpan> <>9__52_10; //Field offset: 0x58
		[Nullable(0)]
		public static TryFormat<DateTime> <>9__52_11; //Field offset: 0x60
		[Nullable(0)]
		public static TryFormat<DateTimeOffset> <>9__52_12; //Field offset: 0x68
		[Nullable(0)]
		public static TryFormat<Decimal> <>9__52_13; //Field offset: 0x70
		[Nullable(0)]
		public static TryFormat<Guid> <>9__52_14; //Field offset: 0x78
		[Nullable(0)]
		public static TryFormat<IntPtr> <>9__52_15; //Field offset: 0x80
		[Nullable(0)]
		public static TryFormat<UIntPtr> <>9__52_16; //Field offset: 0x88

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_0(sbyte x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_1(short x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_10(TimeSpan x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_11(DateTime x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_12(DateTimeOffset x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_13(decimal x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_14(Guid x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_15(IntPtr x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_16(UIntPtr x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_2(int x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_3(long x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_4(byte x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_5(ushort x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_6(uint x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_7(ulong x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_8(float x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__52_9(double x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

	}

	[CompilerGenerated]
	private sealed class <>c__170
	{
		[Nullable(0)]
		public static readonly <>c__170<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TryFormat<Nullable`1<T>> <>9__170_0; //Field offset: 0x0

		private static <>c__170`1() { }

		public <>c__170`1() { }

		[NullableContext(0)]
		internal bool <CreateNullableFormatter>b__170_0(Nullable<T> x, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

	}

	[NullableContext(0)]
	internal static class FormatterCache
	{
		[Nullable(1)]
		public static TryFormat<T> TryFormatDelegate; //Field offset: 0x0

		private static FormatterCache`1() { }

		private static bool TryFormatDefault(T value, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

		private static bool TryFormatString(T value, Span<Char> dest, out int written, ReadOnlySpan<Char> format) { }

	}

	[NullableContext(0)]
	internal sealed class TryFormat : MulticastDelegate
	{

		public TryFormat`1(object object, IntPtr method) { }

		public override bool Invoke(T value, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format) { }

	}

	[Nullable(2)]
	[ThreadStatic]
	private static Char[] scratchBuffer; //Field offset: 0x80000000
	[ThreadStatic]
	internal static bool scratchBufferUsed; //Field offset: 0x80000008
	private static char newLine1; //Field offset: 0x0
	private static char newLine2; //Field offset: 0x2
	private static bool crlf; //Field offset: 0x4
	[Nullable(2)]
	private Char[] buffer; //Field offset: 0x0
	private int index; //Field offset: 0x8
	private bool disposeImmediately; //Field offset: 0xC

	private static Utf16ValueStringBuilder() { }

	public Utf16ValueStringBuilder(bool disposeImmediately) { }

	public override void Advance(int count) { }

	public void Append(char value, int repeatCount) { }

	[NullableContext(0)]
	public void Append(ReadOnlySpan<Char> value) { }

	public void Append(string value, int startIndex, int count) { }

	public void Append(string value) { }

	public void AppendFormat(string format, T1 arg1) { }

	public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) { }

	public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }

	public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3) { }

	public void AppendFormat(string format, T1 arg1, T2 arg2) { }

	private void AppendFormatInternal(T arg, int width, ReadOnlySpan<Char> format, string argName) { }

	private static object CreateFormatter(Type type) { }

	[NullableContext(0)]
	private static TryFormat<Nullable`1<T>> CreateNullableFormatter() { }

	public override void Dispose() { }

	[NullableContext(0)]
	public override Span<Char> GetSpan(int sizeHint) { }

	public void Grow(int sizeHint) { }

	private void ThrowArgumentException(string paramName) { }

	private static void ThrowFormatException() { }

	private static void ThrowNestedException() { }

	public virtual string ToString() { }

}

