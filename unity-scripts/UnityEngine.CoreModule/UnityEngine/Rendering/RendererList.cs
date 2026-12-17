using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Rendering.RendererUtils")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/RendererList.h")]
public struct RendererList
{
	internal UIntPtr context = (UIntPtr)0u;

	internal uint index = 0u;

	internal uint frame = 0u;

	internal uint type = 0u;

	public static readonly RendererList nullRendererList;

	public bool isValid => false;

	internal RendererList(UIntPtr ctx, uint indx)
	{
	}

	[SpecialName]
	private static bool get_isValid_Injected(ref RendererList _unity_self)
	{
		return false;
	}
}
