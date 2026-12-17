using System;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeClass("GfxBufferID")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
public readonly struct GraphicsBufferHandle : IEquatable<GraphicsBufferHandle>
{
	public readonly uint value;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(GraphicsBufferHandle other)
	{
		return false;
	}
}
