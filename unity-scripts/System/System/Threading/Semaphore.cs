using System.Runtime.InteropServices;

namespace System.Threading;

[ComVisible(false)]
public sealed class Semaphore : WaitHandle
{
	internal static IntPtr CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode)
	{
		errorCode = default;
		return (IntPtr)0;
	}

	private unsafe static IntPtr CreateSemaphore_icall(int initialCount, int maximumCount, char* name, int name_length, out int errorCode)
	{
		errorCode = default;
		return (IntPtr)0;
	}

	internal static bool ReleaseSemaphore_internal(IntPtr handle, int releaseCount, out int previousCount)
	{
		previousCount = default;
		return false;
	}
}
