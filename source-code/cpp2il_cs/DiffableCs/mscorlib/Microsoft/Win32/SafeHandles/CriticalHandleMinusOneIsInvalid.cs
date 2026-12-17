namespace Microsoft.Win32.SafeHandles;

public abstract class CriticalHandleMinusOneIsInvalid : CriticalHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 64
	}

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	protected CriticalHandleMinusOneIsInvalid() { }

	public virtual bool get_IsInvalid() { }

}

