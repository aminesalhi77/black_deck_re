using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeGssNameHandle : SafeHandle
{
	public override bool IsInvalid => false;

	public static SafeGssNameHandle CreateUser(string name)
	{
		return null;
	}

	public static SafeGssNameHandle CreatePrincipal(string name)
	{
		return null;
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
