namespace System.Threading;

[ComVisible(False)]
public sealed class Semaphore : WaitHandle
{

	private static IntPtr CreateSemaphore_icall(int initialCount, int maximumCount, Char* name, int name_length, out int errorCode) { }

	internal static IntPtr CreateSemaphore_internal(int initialCount, int maximumCount, string name, out int errorCode) { }

	internal static bool ReleaseSemaphore_internal(IntPtr handle, int releaseCount, out int previousCount) { }

}

