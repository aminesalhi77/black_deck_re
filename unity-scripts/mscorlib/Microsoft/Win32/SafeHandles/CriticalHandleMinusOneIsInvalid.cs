using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

public abstract class CriticalHandleMinusOneIsInvalid : CriticalHandle
{
	public override bool IsInvalid => false;

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	protected CriticalHandleMinusOneIsInvalid()
		: base((IntPtr)0)
	{
	}
}
