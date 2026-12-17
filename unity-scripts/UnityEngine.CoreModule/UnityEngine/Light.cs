using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
[NativeHeader("Runtime/Camera/Light.h")]
[RequireComponent(typeof(Transform))]
public sealed class Light : Behaviour
{
	private int m_BakedIndex;

	[NativeProperty("LightType")]
	public LightType type
	{
		get
		{
			return LightType.Spot;
		}
		set
		{
		}
	}

	[NativeProperty("LightShape")]
	public LightShape shape
	{
		get
		{
			return LightShape.Cone;
		}
		set
		{
		}
	}

	public float spotAngle
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float innerSpotAngle
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float colorTemperature
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool useColorTemperature
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float intensity
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float bounceIntensity
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool useBoundingSphereOverride
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Vector4 boundingSphereOverride
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool useViewFrustumForShadowCasterCull
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int shadowCustomResolution
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float shadowBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float shadowNormalBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float shadowNearPlane
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool useShadowMatrixOverride
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Matrix4x4 shadowMatrixOverride
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float range
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Flare flare
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public LightBakingOutput bakingOutput
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int cullingMask
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int renderingLayerMask
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public LightShadowCasterMode lightShadowCasterMode
	{
		get
		{
			return LightShadowCasterMode.Default;
		}
		set
		{
		}
	}

	public LightShadows shadows
	{
		[NativeMethod("GetShadowType")]
		get
		{
			return LightShadows.None;
		}
		[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = true, ThrowsException = true)]
		set
		{
		}
	}

	public float shadowStrength
	{
		get
		{
			return 0f;
		}
		[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = true)]
		set
		{
		}
	}

	public LightShadowResolution shadowResolution
	{
		get
		{
			return LightShadowResolution.Low;
		}
		[FreeFunction("Light_Bindings::SetShadowResolution", HasExplicitThis = true, ThrowsException = true)]
		set
		{
		}
	}

	[Obsolete("Shadow softness is removed in Unity 5.0+", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public float shadowSoftness
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("Shadow softness is removed in Unity 5.0+", true)]
	public float shadowSoftnessFade
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float[] layerShadowCullDistances
	{
		[FreeFunction("Light_Bindings::GetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = false)]
		get
		{
			return null;
		}
		[FreeFunction("Light_Bindings::SetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = true)]
		set
		{
		}
	}

	public float cookieSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Texture cookie
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public LightRenderMode renderMode
	{
		get
		{
			return LightRenderMode.Auto;
		}
		[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = true, ThrowsException = true)]
		set
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("warning bakedIndex has been removed please use bakingOutput.isBaked instead.", true)]
	public int bakedIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int commandBufferCount => 0;

	[Obsolete("Use QualitySettings.pixelLightCount instead.")]
	public static int pixelLightCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[Obsolete("light.shadowConstantBias was removed, use light.shadowBias", true)]
	public float shadowConstantBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("light.shadowObjectSizeBias was removed, use light.shadowBias", true)]
	public float shadowObjectSizeBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete("light.attenuate was removed; all lights always attenuate now", true)]
	public bool attenuate
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void Reset()
	{
	}

	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer)
	{
	}

	[FreeFunction("Light_Bindings::AddCommandBuffer", HasExplicitThis = true)]
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask)
	{
	}

	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ComputeQueueType queueType)
	{
	}

	[FreeFunction("Light_Bindings::AddCommandBufferAsync", HasExplicitThis = true)]
	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask, ComputeQueueType queueType)
	{
	}

	public void RemoveCommandBuffer(LightEvent evt, CommandBuffer buffer)
	{
	}

	public void RemoveCommandBuffers(LightEvent evt)
	{
	}

	public void RemoveAllCommandBuffers()
	{
	}

	[FreeFunction("Light_Bindings::GetCommandBuffers", HasExplicitThis = true)]
	public CommandBuffer[] GetCommandBuffers(LightEvent evt)
	{
		return null;
	}

	[FreeFunction("Light_Bindings::GetLights")]
	[Obsolete("Light.GetLights has been deprecated, use FindObjectsOfType in combination with light.cullingmask/light.type", false)]
	public static Light[] GetLights(LightType type, int layer)
	{
		return null;
	}

	[SpecialName]
	private void get_color_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_color_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void get_boundingSphereOverride_Injected(out Vector4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_boundingSphereOverride_Injected(ref Vector4 value)
	{
	}

	[SpecialName]
	private void get_shadowMatrixOverride_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_shadowMatrixOverride_Injected(ref Matrix4x4 value)
	{
	}

	[SpecialName]
	private void get_bakingOutput_Injected(out LightBakingOutput ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_bakingOutput_Injected(ref LightBakingOutput value)
	{
	}
}
