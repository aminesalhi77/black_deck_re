using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeType("Runtime/Graphics/Mesh/SpriteRenderer.h")]
[RequireComponent(typeof(Transform))]
public sealed class SpriteRenderer : Renderer
{
	private UnityEvent<SpriteRenderer> m_SpriteChangeEvent;

	public Sprite sprite => null;

	public Color color
	{
		set
		{
		}
	}

	[RequiredByNativeCode]
	private void InvokeSpriteChanged()
	{
	}

	[SpecialName]
	private void set_color_Injected(ref Color value)
	{
	}
}
