namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GraphicsSettings.h")]
[StaticAccessor("GetGraphicsSettings()", StaticAccessorType::Dot (0))]
public sealed class GraphicsSettings : object
{

	public static RenderPipelineAsset currentRenderPipeline
	{
		 get { } //Length: 144
	}

	public static RenderPipelineAsset defaultRenderPipeline
	{
		 get { } //Length: 144
	}

	[NativeName("CurrentRenderPipeline")]
	private static ScriptableObject INTERNAL_currentRenderPipeline
	{
		private get { } //Length: 40
	}

	[NativeName("DefaultRenderPipeline")]
	private static ScriptableObject INTERNAL_defaultRenderPipeline
	{
		private get { } //Length: 40
	}

	public static bool lightsUseLinearIntensity
	{
		 get { } //Length: 40
	}

	public static RenderPipelineAsset renderPipelineAsset
	{
		 get { } //Length: 4
	}

	public static RenderPipelineAsset get_currentRenderPipeline() { }

	public static RenderPipelineAsset get_defaultRenderPipeline() { }

	private static ScriptableObject get_INTERNAL_currentRenderPipeline() { }

	private static ScriptableObject get_INTERNAL_defaultRenderPipeline() { }

	public static bool get_lightsUseLinearIntensity() { }

	public static RenderPipelineAsset get_renderPipelineAsset() { }

}

