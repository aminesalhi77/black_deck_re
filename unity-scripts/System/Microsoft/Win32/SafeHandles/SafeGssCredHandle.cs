using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

internal class SafeGssCredHandle : SafeHandle
{
	public override bool IsInvalid => false;

	public static SafeGssCredHandle Create(string username, string password, bool isNtlmOnly)
	{
		return null;
	}

	private SafeGssCredHandle()
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
