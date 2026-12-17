namespace System.Reflection.Internal;

internal static class FileStreamReadLightUp
{
	internal static bool readFileNotAvailable; //Field offset: 0x0

	private static FileStreamReadLightUp() { }

	[NullableContext(1)]
	internal static SafeHandle GetSafeFileHandle(Stream stream) { }

	[NullableContext(1)]
	internal static bool IsFileStream(Stream stream) { }

	internal static bool TryReadFile(Stream stream, Byte* buffer, long start, int size) { }

}

