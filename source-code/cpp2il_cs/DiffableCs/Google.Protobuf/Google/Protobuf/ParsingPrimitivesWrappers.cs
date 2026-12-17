namespace Google.Protobuf;

internal static class ParsingPrimitivesWrappers
{

	internal static Nullable<Boolean> ReadBoolWrapper(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Boolean> ReadBoolWrapper(ref ParseContext ctx) { }

	internal static Nullable<Double> ReadDoubleWrapperLittleEndian(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Double> ReadDoubleWrapperLittleEndian(ref ParseContext ctx) { }

	internal static Nullable<Double> ReadDoubleWrapperSlow(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Double> ReadDoubleWrapperSlow(ref ParseContext ctx) { }

	internal static Nullable<Single> ReadFloatWrapperLittleEndian(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Single> ReadFloatWrapperLittleEndian(ref ParseContext ctx) { }

	internal static Nullable<Single> ReadFloatWrapperSlow(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Single> ReadFloatWrapperSlow(ref ParseContext ctx) { }

	internal static Nullable<Int32> ReadInt32Wrapper(ref ParseContext ctx) { }

	internal static Nullable<Int32> ReadInt32Wrapper(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<Int64> ReadInt64Wrapper(ref ParseContext ctx) { }

	internal static Nullable<Int64> ReadInt64Wrapper(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<UInt32> ReadUInt32Wrapper(ref ParseContext ctx) { }

	internal static Nullable<UInt32> ReadUInt32Wrapper(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<UInt32> ReadUInt32WrapperSlow(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<UInt64> ReadUInt64Wrapper(ref ParseContext ctx) { }

	internal static Nullable<UInt64> ReadUInt64Wrapper(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

	internal static Nullable<UInt64> ReadUInt64WrapperSlow(ref ReadOnlySpan<Byte>& buffer, ref ParserInternalState state) { }

}

