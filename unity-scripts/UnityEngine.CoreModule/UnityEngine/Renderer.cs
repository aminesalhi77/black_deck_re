using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
[RequireComponent(typeof(Transform))]
[NativeHeader("Runtime/Graphics/Renderer.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
public class Renderer : Component
{
	public Bounds bounds
	{
		[FreeFunction(Name = "RendererScripting::GetWorldBounds", HasExplicitThis = true)]
		get
		{
			return default;
		}
	}

	public bool enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isVisible
	{
		[NativeName("IsVisibleInScene")]
		get
		{
			return false;
		}
	}

	public ShadowCastingMode shadowCastingMode
	{
		get
		{
			return ShadowCastingMode.Off;
		}
		set
		{
		}
	}

	public bool receiveShadows
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public MotionVectorGenerationMode motionVectorGenerationMode
	{
		get
		{
			return MotionVectorGenerationMode.Camera;
		}
		set
		{
		}
	}

	public LightProbeUsage lightProbeUsage
	{
		get
		{
			return LightProbeUsage.Off;
		}
		set
		{
		}
	}

	public ReflectionProbeUsage reflectionProbeUsage
	{
		get
		{
			return ReflectionProbeUsage.Off;
		}
		set
		{
		}
	}

	public int sortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int sortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal int sortingGroupID => 0;

	internal int sortingGroupOrder => 0;

	public Transform probeAnchor
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material[] materials
	{
		set
		{
		}
	}

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material sharedMaterial
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material[] sharedMaterials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = true)]
	private Material GetMaterial()
	{
		return null;
	}

	[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = true)]
	private Material GetSharedMaterial()
	{
		return null;
	}

	[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = true)]
	private void SetMaterial(Material m)
	{
	}

	[FreeFunction(Name = "RendererScripting::GetSharedMaterialArray", HasExplicitThis = true)]
	private void CopySharedMaterialArray([Out] Material[] m)
	{
	}

	[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = true)]
	private void SetMaterialArray([NotNull("ArgumentNullException")] Material[] m, int length)
	{
	}

	private void SetMaterialArray(Material[] m)
	{
	}

	[FreeFunction(Name = "RendererScripting::SetPropertyBlock", HasExplicitThis = true)]
	internal void Internal_SetPropertyBlock(MaterialPropertyBlock properties)
	{
	}

	[FreeFunction(Name = "RendererScripting::GetPropertyBlock", HasExplicitThis = true)]
	internal void Internal_GetPropertyBlock([NotNull("ArgumentNullException")] MaterialPropertyBlock dest)
	{
	}

	[FreeFunction(Name = "RendererScripting::SetPropertyBlockMaterialIndex", HasExplicitThis = true)]
	internal void Internal_SetPropertyBlockMaterialIndex(MaterialPropertyBlock properties, int materialIndex)
	{
	}

	[FreeFunction(Name = "RendererScripting::GetPropertyBlockMaterialIndex", HasExplicitThis = true)]
	internal void Internal_GetPropertyBlockMaterialIndex([NotNull("ArgumentNullException")] MaterialPropertyBlock dest, int materialIndex)
	{
	}

	[FreeFunction(Name = "RendererScripting::HasPropertyBlock", HasExplicitThis = true)]
	public bool HasPropertyBlock()
	{
		return false;
	}

	public void SetPropertyBlock(MaterialPropertyBlock properties)
	{
	}

	public void SetPropertyBlock(MaterialPropertyBlock properties, int materialIndex)
	{
	}

	public void GetPropertyBlock(MaterialPropertyBlock properties)
	{
	}

	public void GetPropertyBlock(MaterialPropertyBlock properties, int materialIndex)
	{
	}

	private int GetMaterialCount()
	{
		return 0;
	}

	[NativeName("GetMaterialArray")]
	private Material[] GetSharedMaterialArray()
	{
		return null;
	}

	public void GetSharedMaterials(List<Material> m)
	{
	}

	[SpecialName]
	private void get_bounds_Injected(out Bounds ret)
	{
		ret = default;
	}
}
