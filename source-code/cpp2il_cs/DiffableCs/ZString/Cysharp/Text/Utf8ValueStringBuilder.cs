namespace Cysharp.Text;

[Nullable(0)]
[NullableContext(1)]
public struct Utf8ValueStringBuilder : IDisposable, IBufferWriter<Byte>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TryFormat<Byte> <>9__36_0; //Field offset: 0x8
		[Nullable(0)]
		public static TryFormat<DateTime> <>9__36_1; //Field offset: 0x10
		[Nullable(0)]
		public static TryFormat<DateTimeOffset> <>9__36_2; //Field offset: 0x18
		[Nullable(0)]
		public static TryFormat<Decimal> <>9__36_3; //Field offset: 0x20
		[Nullable(0)]
		public static TryFormat<Double> <>9__36_4; //Field offset: 0x28
		[Nullable(0)]
		public static TryFormat<Int16> <>9__36_5; //Field offset: 0x30
		[Nullable(0)]
		public static TryFormat<Int32> <>9__36_6; //Field offset: 0x38
		[Nullable(0)]
		public static TryFormat<Int64> <>9__36_7; //Field offset: 0x40
		[Nullable(0)]
		public static TryFormat<SByte> <>9__36_8; //Field offset: 0x48
		[Nullable(0)]
		public static TryFormat<Single> <>9__36_9; //Field offset: 0x50
		[Nullable(0)]
		public static TryFormat<TimeSpan> <>9__36_10; //Field offset: 0x58
		[Nullable(0)]
		public static TryFormat<UInt16> <>9__36_11; //Field offset: 0x60
		[Nullable(0)]
		public static TryFormat<UInt32> <>9__36_12; //Field offset: 0x68
		[Nullable(0)]
		public static TryFormat<UInt64> <>9__36_13; //Field offset: 0x70
		[Nullable(0)]
		public static TryFormat<Guid> <>9__36_14; //Field offset: 0x78
		[Nullable(0)]
		public static TryFormat<Boolean> <>9__36_15; //Field offset: 0x80
		[Nullable(0)]
		public static TryFormat<IntPtr> <>9__36_16; //Field offset: 0x88
		[Nullable(0)]
		public static TryFormat<UIntPtr> <>9__36_17; //Field offset: 0x90

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_0(byte x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_1(DateTime x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_10(TimeSpan x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_11(ushort x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_12(uint x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_13(ulong x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_14(Guid x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_15(bool x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_16(IntPtr x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_17(UIntPtr x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_2(DateTimeOffset x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_3(decimal x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_4(double x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_5(short x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_6(int x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_7(long x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_8(sbyte x, Span<Byte> dest, out int written, StandardFormat format) { }

		[NullableContext(0)]
		internal bool <CreateFormatter>b__36_9(float x, Span<Byte> dest, out int written, StandardFormat format) { }

	}

	[CompilerGenerated]
	private sealed class <>c__150
	{
		[Nullable(0)]
		public static readonly <>c__150<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static TryFormat<Nullable`1<T>> <>9__150_0; //Field offset: 0x0

		private static <>c__150`1() { }

		public <>c__150`1() { }

		[NullableContext(0)]
		internal bool <CreateNullableFormatter>b__150_0(Nullable<T> x, Span<Byte> destination, out int written, StandardFormat format) { }

	}

	[NullableContext(0)]
	internal static class FormatterCache
	{
		[Nullable(1)]
		public static TryFormat<T> TryFormatDelegate; //Field offset: 0x0

		private static FormatterCache`1() { }

		private static bool TryFormatDefault(T value, Span<Byte> dest, out int written, StandardFormat format) { }

	}

	[NullableContext(0)]
	internal sealed class TryFormat : MulticastDelegate
	{

		public TryFormat`1(object object, IntPtr method) { }

		public override bool Invoke(T value, Span<Byte> destination, out int written, StandardFormat format) { }

	}

	[Nullable(2)]
	[ThreadStatic]
	private static Byte[] scratchBuffer; //Field offset: 0x80000000
	[ThreadStatic]
	internal static bool scratchBufferUsed; //Field offset: 0x80000008
	private static Encoding UTF8NoBom; //Field offset: 0x0
	private static byte newLine1; //Field offset: 0x8
	private static byte newLine2; //Field offset: 0x9
	private static bool crlf; //Field offset: 0xA
	[Nullable(2)]
	private Byte[] buffer; //Field offset: 0x0
	private int index; //Field offset: 0x8
	private bool disposeImmediately; //Field offset: 0xC

	private static Utf8ValueStringBuilder() { }

	public Utf8ValueStringBuilder(bool disposeImmediately) { }

	public override void Advance(int count) { }

	private static object CreateFormatter(Type type) { }

	[NullableContext(0)]
	private static TryFormat<Nullable`1<T>> CreateNullableFormatter() { }

	public override void Dispose() { }

	[NullableContext(0)]
	public override Span<Byte> GetSpan(int sizeHint) { }

	public void Grow(int sizeHint) { }

	private static void ThrowNestedException() { }

	public virtual string ToString() { }

}

