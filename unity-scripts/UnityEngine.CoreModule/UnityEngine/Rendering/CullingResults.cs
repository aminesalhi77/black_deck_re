using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableCulling.h")]
[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
public struct CullingResults : IEquatable<CullingResults>
{
	internal IntPtr ptr;

	private unsafe CullingAllocationInfo* m_AllocationInfo;

	public bool Equals(CullingResults other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(CullingResults left, CullingResults right)
	{
		return false;
	}
}
