using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cysharp.Net.Http;

internal sealed class YahaRuntimeSafeHandle : SafeHandle
{
	public override bool IsInvalid => false;

	public unsafe YahaRuntimeSafeHandle(YahaNativeRuntimeContext* runtime)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe YahaNativeRuntimeContext* DangerousGet()
	{
		return null;
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
