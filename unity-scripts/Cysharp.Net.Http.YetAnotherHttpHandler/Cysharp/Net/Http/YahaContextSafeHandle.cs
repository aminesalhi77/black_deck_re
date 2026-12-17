using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cysharp.Net.Http;

internal sealed class YahaContextSafeHandle : SafeHandle
{
	private YahaRuntimeSafeHandle? _parent;

	private readonly int _instanceId;

	public override bool IsInvalid => false;

	public unsafe YahaContextSafeHandle(YahaNativeContext* context, int instanceId)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe YahaNativeContext* DangerousGet()
	{
		return null;
	}

	public void SetParent(YahaRuntimeSafeHandle parent)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
