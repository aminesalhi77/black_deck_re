using System;
using System.Runtime.InteropServices;

internal static class Interop
{
	internal static class Kernel32
	{
		[PreserveSig]
		internal unsafe static extern int ReadFile(SafeHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero);
	}
}
