namespace System.Reflection.Internal;

[Extension]
internal static class StreamExtensions
{

	[Extension]
	internal static void CopyTo(Stream source, Byte* destination, int size) { }

	[NullableContext(1)]
	internal static int GetAndValidateSize(Stream stream, int size, string streamParameterName) { }

}

