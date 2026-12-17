namespace Google.Protobuf;

public static class FieldCodec
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ValueReader<String> <>9__16_0; //Field offset: 0x8
		public static ValueWriter<String> <>9__16_1; //Field offset: 0x10
		public static ValueReader<ByteString> <>9__17_0; //Field offset: 0x18
		public static ValueWriter<ByteString> <>9__17_1; //Field offset: 0x20
		public static ValueReader<Boolean> <>9__18_0; //Field offset: 0x28
		public static ValueWriter<Boolean> <>9__18_1; //Field offset: 0x30
		public static ValueReader<Int32> <>9__19_0; //Field offset: 0x38
		public static ValueWriter<Int32> <>9__19_1; //Field offset: 0x40
		public static ValueReader<UInt32> <>9__23_0; //Field offset: 0x48
		public static ValueWriter<UInt32> <>9__23_1; //Field offset: 0x50
		public static ValueReader<Int64> <>9__24_0; //Field offset: 0x58
		public static ValueWriter<Int64> <>9__24_1; //Field offset: 0x60
		public static ValueReader<UInt64> <>9__28_0; //Field offset: 0x68
		public static ValueWriter<UInt64> <>9__28_1; //Field offset: 0x70
		public static ValueReader<Single> <>9__29_0; //Field offset: 0x78
		public static ValueWriter<Single> <>9__29_1; //Field offset: 0x80
		public static ValueReader<Double> <>9__30_0; //Field offset: 0x88
		public static ValueWriter<Double> <>9__30_1; //Field offset: 0x90

		private static <>c() { }

		public <>c() { }

		internal bool <ForBool>b__18_0(ref ParseContext ctx) { }

		internal void <ForBool>b__18_1(ref WriteContext ctx, bool value) { }

		internal ByteString <ForBytes>b__17_0(ref ParseContext ctx) { }

		internal void <ForBytes>b__17_1(ref WriteContext ctx, ByteString value) { }

		internal double <ForDouble>b__30_0(ref ParseContext ctx) { }

		internal void <ForDouble>b__30_1(ref WriteContext output, double value) { }

		internal float <ForFloat>b__29_0(ref ParseContext ctx) { }

		internal void <ForFloat>b__29_1(ref WriteContext output, float value) { }

		internal int <ForInt32>b__19_0(ref ParseContext ctx) { }

		internal void <ForInt32>b__19_1(ref WriteContext output, int value) { }

		internal long <ForInt64>b__24_0(ref ParseContext ctx) { }

		internal void <ForInt64>b__24_1(ref WriteContext output, long value) { }

		internal string <ForString>b__16_0(ref ParseContext ctx) { }

		internal void <ForString>b__16_1(ref WriteContext ctx, string value) { }

		internal uint <ForUInt32>b__23_0(ref ParseContext ctx) { }

		internal void <ForUInt32>b__23_1(ref WriteContext output, uint value) { }

		internal ulong <ForUInt64>b__28_0(ref ParseContext ctx) { }

		internal void <ForUInt64>b__28_1(ref WriteContext output, ulong value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__32
	{
		public static readonly <>c__32<T> <>9; //Field offset: 0x0
		public static ValueWriter<T> <>9__32_1; //Field offset: 0x0
		public static ValuesMerger<T> <>9__32_3; //Field offset: 0x0
		public static Func<T, Int32> <>9__32_4; //Field offset: 0x0

		private static <>c__32`1() { }

		public <>c__32`1() { }

		internal void <ForMessage>b__32_1(ref WriteContext output, T value) { }

		internal bool <ForMessage>b__32_3(ref T v, T v2) { }

		internal int <ForMessage>b__32_4(T message) { }

	}

	[CompilerGenerated]
	private sealed class <>c__34
	{
		public static readonly <>c__34<T> <>9; //Field offset: 0x0
		public static ValuesMerger<T> <>9__34_3; //Field offset: 0x0

		private static <>c__34`1() { }

		public <>c__34`1() { }

		internal bool <ForClassWrapper>b__34_3(ref T v, T v2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__35
	{
		public static readonly <>c__35<T> <>9; //Field offset: 0x0
		public static ValuesMerger<Nullable<T>> <>9__35_2; //Field offset: 0x0

		private static <>c__35`1() { }

		public <>c__35`1() { }

		internal bool <ForStructWrapper>b__35_2(ref Nullable<T>& v, Nullable<T> v2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public Func<Int32, T> fromInt32; //Field offset: 0x0
		public Func<T, Int32> toInt32; //Field offset: 0x0

		public <>c__DisplayClass31_0`1() { }

		internal T <ForEnum>b__0(ref ParseContext ctx) { }

		internal void <ForEnum>b__1(ref WriteContext output, T value) { }

		internal int <ForEnum>b__2(T value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public MessageParser<T> parser; //Field offset: 0x0

		public <>c__DisplayClass32_0`1() { }

		internal T <ForMessage>b__0(ref ParseContext ctx) { }

		internal void <ForMessage>b__2(ref ParseContext ctx, ref T v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public FieldCodec<T> nestedCodec; //Field offset: 0x0

		public <>c__DisplayClass34_0`1() { }

		internal T <ForClassWrapper>b__0(ref ParseContext ctx) { }

		internal void <ForClassWrapper>b__1(ref WriteContext output, T value) { }

		internal void <ForClassWrapper>b__2(ref ParseContext ctx, ref T v) { }

		internal int <ForClassWrapper>b__4(T value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public FieldCodec<T> nestedCodec; //Field offset: 0x0

		public <>c__DisplayClass35_0`1() { }

		internal void <ForStructWrapper>b__0(ref WriteContext output, Nullable<T> value) { }

		internal void <ForStructWrapper>b__1(ref ParseContext ctx, ref Nullable<T>& v) { }

		internal int <ForStructWrapper>b__3(Nullable<T> value) { }

	}

	private static class WrapperCodecs
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public FieldCodec<T> nestedCoded; //Field offset: 0x0

			public <>c__DisplayClass3_0`1() { }

			internal Nullable<T> <GetReader>b__0(ref ParseContext ctx) { }

		}

		private static readonly Dictionary<Type, Object> Codecs; //Field offset: 0x0
		private static readonly Dictionary<Type, Object> Readers; //Field offset: 0x8

		private static WrapperCodecs() { }

		internal static int CalculateSize(T value, FieldCodec<T> codec) { }

		internal static FieldCodec<T> GetCodec() { }

		internal static ValueReader<Nullable`1<T>> GetReader() { }

		internal static T Read(ref ParseContext ctx, FieldCodec<T> codec) { }

		internal static void Write(ref WriteContext ctx, T value, FieldCodec<T> codec) { }

	}


	public static FieldCodec<Boolean> ForBool(uint tag) { }

	public static FieldCodec<Boolean> ForBool(uint tag, bool defaultValue) { }

	public static FieldCodec<ByteString> ForBytes(uint tag, ByteString defaultValue) { }

	public static FieldCodec<ByteString> ForBytes(uint tag) { }

	public static FieldCodec<T> ForClassWrapper(uint tag) { }

	public static FieldCodec<Double> ForDouble(uint tag) { }

	public static FieldCodec<Double> ForDouble(uint tag, double defaultValue) { }

	public static FieldCodec<T> ForEnum(uint tag, Func<T, Int32> toInt32, Func<Int32, T> fromInt32, T defaultValue) { }

	public static FieldCodec<T> ForEnum(uint tag, Func<T, Int32> toInt32, Func<Int32, T> fromInt32) { }

	public static FieldCodec<Single> ForFloat(uint tag) { }

	public static FieldCodec<Single> ForFloat(uint tag, float defaultValue) { }

	public static FieldCodec<Int32> ForInt32(uint tag) { }

	public static FieldCodec<Int32> ForInt32(uint tag, int defaultValue) { }

	public static FieldCodec<Int64> ForInt64(uint tag) { }

	public static FieldCodec<Int64> ForInt64(uint tag, long defaultValue) { }

	public static FieldCodec<T> ForMessage(uint tag, MessageParser<T> parser) { }

	public static FieldCodec<String> ForString(uint tag) { }

	public static FieldCodec<String> ForString(uint tag, string defaultValue) { }

	public static FieldCodec<Nullable`1<T>> ForStructWrapper(uint tag) { }

	public static FieldCodec<UInt32> ForUInt32(uint tag, uint defaultValue) { }

	public static FieldCodec<UInt32> ForUInt32(uint tag) { }

	public static FieldCodec<UInt64> ForUInt64(uint tag) { }

	public static FieldCodec<UInt64> ForUInt64(uint tag, ulong defaultValue) { }

}

