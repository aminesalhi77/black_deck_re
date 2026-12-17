namespace System.Runtime.InteropServices;

public abstract class CriticalHandle : CriticalFinalizerObject, IDisposable
{
	protected IntPtr handle; //Field offset: 0x10
	private bool _isClosed; //Field offset: 0x18

	public bool IsClosed
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 get { } //Length: 8
	}

	public abstract bool IsInvalid
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 get { } //Length: 0
	}

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	protected CriticalHandle(IntPtr invalidHandleValue) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	private void Cleanup() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public override void Dispose() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	protected override void Dispose(bool disposing) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	protected virtual void Finalize() { }

	private static void FireCustomerDebugProbe() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public bool get_IsClosed() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public abstract bool get_IsInvalid() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	protected abstract bool ReleaseHandle() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	protected void SetHandle(IntPtr handle) { }

}

