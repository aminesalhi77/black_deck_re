using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/TrailRenderer.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
public sealed class TrailRenderer : Renderer
{
	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float startWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float endWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}
}
