//Type is in global namespace

internal static class Interop
{
	public static class Kernel32
	{

		internal static int ReadFile(SafeHandle handle, Byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero) { }

	}


}

