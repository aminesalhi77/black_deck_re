using System.Runtime.ConstrainedExecution;

namespace System.Runtime.InteropServices;

public abstract class CriticalHandle : CriticalFinalizerObject, IDisposable
{
	protected IntPtr handle;

	private bool _isClosed;

	public bool IsClosed
	{
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		get
		{
			return false;
		}
	}

	public abstract bool IsInvalid
	{
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		get;
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	protected CriticalHandle(IntPtr invalidHandleValue)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	~CriticalHandle()
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	private void Cleanup()
	{
	}

	private static void FireCustomerDebugProbe()
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	protected void SetHandle(IntPtr handle)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	public void Dispose()
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	protected virtual void Dispose(bool disposing)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	protected abstract bool ReleaseHandle();
}
