using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/LineRenderer.h")]
public sealed class LineRenderer : Renderer
{
	public Color startColor
	{
		set
		{
		}
	}

	public Color endColor
	{
		set
		{
		}
	}

	[Obsolete("Use startColor, endColor or colorGradient instead.", false)]
	public void SetColors(Color start, Color end)
	{
	}

	[SpecialName]
	private void set_startColor_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void set_endColor_Injected(ref Color value)
	{
	}
}
