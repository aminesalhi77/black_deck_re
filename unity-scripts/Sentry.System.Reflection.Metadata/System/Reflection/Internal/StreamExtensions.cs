using System.IO;

namespace System.Reflection.Internal;

internal static class StreamExtensions
{
	internal unsafe static void CopyTo(this Stream source, byte* destination, int size)
	{
	}

	internal static int GetAndValidateSize(Stream stream, int size, string streamParameterName)
	{
		return 0;
	}
}
