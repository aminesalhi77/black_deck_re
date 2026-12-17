namespace System.Reflection.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class MemoryMapLightUp
{

	internal static bool IsAvailable
	{
		internal get { } //Length: 8
	}

	internal static IDisposable CreateMemoryMap(Stream stream) { }

	internal static IDisposable CreateViewAccessor(object memoryMap, long start, int size) { }

	internal static bool get_IsAvailable() { }

	internal static bool TryGetSafeBufferAndPointerOffset(object accessor, out SafeBuffer safeBuffer, out long offset) { }

}

