namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
[NativeHeader("Runtime/Camera/Light.h")]
[RequireComponent(typeof(Transform))]
[RequireComponent(typeof(Transform))]
public sealed class Light : Behaviour
{
	private int m_BakedIndex; //Field offset: 0x18

	[Obsolete("light.attenuate was removed; all lights always attenuate now", True)]
	public bool attenuate
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("warning bakedIndex has been removed please use bakingOutput.isBaked instead.", True)]
	public int bakedIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LightBakingOutput bakingOutput
	{
		 get { } //Length: 104
		 set { } //Length: 68
	}

	public float bounceIntensity
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public Vector4 boundingSphereOverride
	{
		 get { } //Length: 88
		 set { } //Length: 84
	}

	public Color color
	{
		 get { } //Length: 88
		 set { } //Length: 84
	}

	public float colorTemperature
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public int commandBufferCount
	{
		 get { } //Length: 60
	}

	public Texture cookie
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public float cookieSize
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public int cullingMask
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public Flare flare
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public float innerSpotAngle
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public float intensity
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public Single[] layerShadowCullDistances
	{
		[FreeFunction("Light_Bindings::GetLayerShadowCullDistances", HasExplicitThis = True, ThrowsException = False)]
		 get { } //Length: 60
		[FreeFunction("Light_Bindings::SetLayerShadowCullDistances", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 68
	}

	public LightShadowCasterMode lightShadowCasterMode
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	[Obsolete("Use QualitySettings.pixelLightCount instead.")]
	public static int pixelLightCount
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public float range
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public int renderingLayerMask
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public LightRenderMode renderMode
	{
		 get { } //Length: 60
		[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 68
	}

	public float shadowBias
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	[Obsolete("light.shadowConstantBias was removed, use light.shadowBias", True)]
	public float shadowConstantBias
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public int shadowCustomResolution
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public Matrix4x4 shadowMatrixOverride
	{
		 get { } //Length: 108
		 set { } //Length: 68
	}

	public float shadowNearPlane
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	public float shadowNormalBias
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	[Obsolete("light.shadowObjectSizeBias was removed, use light.shadowBias", True)]
	public float shadowObjectSizeBias
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public LightShadowResolution shadowResolution
	{
		 get { } //Length: 60
		[FreeFunction("Light_Bindings::SetShadowResolution", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 68
	}

	public LightShadows shadows
	{
		[NativeMethod("GetShadowType")]
		 get { } //Length: 60
		[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 68
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Shadow softness is removed in Unity 5.0+", True)]
	public float shadowSoftness
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Shadow softness is removed in Unity 5.0+", True)]
	public float shadowSoftnessFade
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public float shadowStrength
	{
		 get { } //Length: 60
		[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = True)]
		 set { } //Length: 76
	}

	[NativeProperty("LightShape")]
	public LightShape shape
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public float spotAngle
	{
		 get { } //Length: 60
		 set { } //Length: 76
	}

	[NativeProperty("LightType")]
	public LightType type
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public bool useBoundingSphereOverride
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public bool useColorTemperature
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public bool useShadowMatrixOverride
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public bool useViewFrustumForShadowCasterCull
	{
		 get { } //Length: 60
		 set { } //Length: 68
	}

	public Light() { }

	[FreeFunction("Light_Bindings::AddCommandBuffer", HasExplicitThis = True)]
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask) { }

	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	[FreeFunction("Light_Bindings::AddCommandBufferAsync", HasExplicitThis = True)]
	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask, ComputeQueueType queueType) { }

	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ComputeQueueType queueType) { }

	public bool get_attenuate() { }

	public int get_bakedIndex() { }

	public LightBakingOutput get_bakingOutput() { }

	private void get_bakingOutput_Injected(out LightBakingOutput ret) { }

	public float get_bounceIntensity() { }

	public Vector4 get_boundingSphereOverride() { }

	private void get_boundingSphereOverride_Injected(out Vector4 ret) { }

	public Color get_color() { }

	private void get_color_Injected(out Color ret) { }

	public float get_colorTemperature() { }

	public int get_commandBufferCount() { }

	public Texture get_cookie() { }

	public float get_cookieSize() { }

	public int get_cullingMask() { }

	public Flare get_flare() { }

	public float get_innerSpotAngle() { }

	public float get_intensity() { }

	[FreeFunction("Light_Bindings::GetLayerShadowCullDistances", HasExplicitThis = True, ThrowsException = False)]
	public Single[] get_layerShadowCullDistances() { }

	public LightShadowCasterMode get_lightShadowCasterMode() { }

	public static int get_pixelLightCount() { }

	public float get_range() { }

	public int get_renderingLayerMask() { }

	public LightRenderMode get_renderMode() { }

	public float get_shadowBias() { }

	public float get_shadowConstantBias() { }

	public int get_shadowCustomResolution() { }

	public Matrix4x4 get_shadowMatrixOverride() { }

	private void get_shadowMatrixOverride_Injected(out Matrix4x4 ret) { }

	public float get_shadowNearPlane() { }

	public float get_shadowNormalBias() { }

	public float get_shadowObjectSizeBias() { }

	public LightShadowResolution get_shadowResolution() { }

	[NativeMethod("GetShadowType")]
	public LightShadows get_shadows() { }

	public float get_shadowSoftness() { }

	public float get_shadowSoftnessFade() { }

	public float get_shadowStrength() { }

	public LightShape get_shape() { }

	public float get_spotAngle() { }

	public LightType get_type() { }

	public bool get_useBoundingSphereOverride() { }

	public bool get_useColorTemperature() { }

	public bool get_useShadowMatrixOverride() { }

	public bool get_useViewFrustumForShadowCasterCull() { }

	[FreeFunction("Light_Bindings::GetCommandBuffers", HasExplicitThis = True)]
	public CommandBuffer[] GetCommandBuffers(LightEvent evt) { }

	[FreeFunction("Light_Bindings::GetLights")]
	[Obsolete("Light.GetLights has been deprecated, use FindObjectsOfType in combination with light.cullingmask/light.type", False)]
	public static Light[] GetLights(LightType type, int layer) { }

	public void RemoveAllCommandBuffers() { }

	public void RemoveCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	public void RemoveCommandBuffers(LightEvent evt) { }

	public void Reset() { }

	public void set_attenuate(bool value) { }

	public void set_bakedIndex(int value) { }

	public void set_bakingOutput(LightBakingOutput value) { }

	private void set_bakingOutput_Injected(ref LightBakingOutput value) { }

	public void set_bounceIntensity(float value) { }

	public void set_boundingSphereOverride(Vector4 value) { }

	private void set_boundingSphereOverride_Injected(ref Vector4 value) { }

	public void set_color(Color value) { }

	private void set_color_Injected(ref Color value) { }

	public void set_colorTemperature(float value) { }

	public void set_cookie(Texture value) { }

	public void set_cookieSize(float value) { }

	public void set_cullingMask(int value) { }

	public void set_flare(Flare value) { }

	public void set_innerSpotAngle(float value) { }

	public void set_intensity(float value) { }

	[FreeFunction("Light_Bindings::SetLayerShadowCullDistances", HasExplicitThis = True, ThrowsException = True)]
	public void set_layerShadowCullDistances(Single[] value) { }

	public void set_lightShadowCasterMode(LightShadowCasterMode value) { }

	public static void set_pixelLightCount(int value) { }

	public void set_range(float value) { }

	public void set_renderingLayerMask(int value) { }

	[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = True, ThrowsException = True)]
	public void set_renderMode(LightRenderMode value) { }

	public void set_shadowBias(float value) { }

	public void set_shadowConstantBias(float value) { }

	public void set_shadowCustomResolution(int value) { }

	public void set_shadowMatrixOverride(Matrix4x4 value) { }

	private void set_shadowMatrixOverride_Injected(ref Matrix4x4 value) { }

	public void set_shadowNearPlane(float value) { }

	public void set_shadowNormalBias(float value) { }

	public void set_shadowObjectSizeBias(float value) { }

	[FreeFunction("Light_Bindings::SetShadowResolution", HasExplicitThis = True, ThrowsException = True)]
	public void set_shadowResolution(LightShadowResolution value) { }

	[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
	public void set_shadows(LightShadows value) { }

	public void set_shadowSoftness(float value) { }

	public void set_shadowSoftnessFade(float value) { }

	[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = True)]
	public void set_shadowStrength(float value) { }

	public void set_shape(LightShape value) { }

	public void set_spotAngle(float value) { }

	public void set_type(LightType value) { }

	public void set_useBoundingSphereOverride(bool value) { }

	public void set_useColorTemperature(bool value) { }

	public void set_useShadowMatrixOverride(bool value) { }

	public void set_useViewFrustumForShadowCasterCull(bool value) { }

}

