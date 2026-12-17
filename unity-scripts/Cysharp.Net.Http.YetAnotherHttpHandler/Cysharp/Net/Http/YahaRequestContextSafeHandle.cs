using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Cysharp.Net.Http;

internal sealed class YahaRequestContextSafeHandle : SafeHandle
{
	private YahaContextSafeHandle? _parent;

	private readonly int _requestSequence;

	public override bool IsInvalid => false;

	public unsafe YahaRequestContextSafeHandle(YahaNativeRequestContext* context, int requestSequence)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe YahaNativeRequestContext* DangerousGet()
	{
		return null;
	}

	public void SetParent(YahaContextSafeHandle parent)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
