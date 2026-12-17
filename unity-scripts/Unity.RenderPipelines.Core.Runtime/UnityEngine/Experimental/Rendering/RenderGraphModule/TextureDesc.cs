using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule;

public struct TextureDesc
{
	public TextureSizeMode sizeMode = TextureSizeMode.Explicit;

	public int width = 0;

	public int height = 0;

	public int slices = 0;

	public Vector2 scale = default;

	public ScaleFunc func = null;

	public DepthBits depthBufferBits = DepthBits.None;

	public GraphicsFormat colorFormat = GraphicsFormat.None;

	public FilterMode filterMode = FilterMode.Point;

	public TextureWrapMode wrapMode = TextureWrapMode.Repeat;

	public TextureDimension dimension = TextureDimension.None;

	public bool enableRandomWrite = false;

	public bool useMipMap = false;

	public bool autoGenerateMips = false;

	public bool isShadowMap = false;

	public int anisoLevel = 0;

	public float mipMapBias = 0f;

	public MSAASamples msaaSamples = (MSAASamples)0;

	public bool bindTextureMS = false;

	public bool useDynamicScale = false;

	public RenderTextureMemoryless memoryless = RenderTextureMemoryless.None;

	public VRTextureUsage vrUsage = VRTextureUsage.None;

	public string name = null;

	public FastMemoryDesc fastMemoryDesc = default;

	public bool fallBackToBlackTexture = false;

	public bool disableFallBackToImportedTexture = false;

	public bool clearBuffer = false;

	public Color clearColor = default;

	private void InitDefaultValues(bool dynamicResolution, bool xrReady)
	{
	}

	public TextureDesc(int width, int height, bool dynamicResolution = false, bool xrReady = false)
	{
	}

	public TextureDesc(Vector2 scale, bool dynamicResolution = false, bool xrReady = false)
	{
	}

	public TextureDesc(ScaleFunc func, bool dynamicResolution = false, bool xrReady = false)
	{
	}

	public TextureDesc(TextureDesc input)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
